using Microsoft.Extensions.DependencyInjection;
using OWA.Adapters;
using OWA.Clients;
using OWA.Interfaces;
using OWA.Services;
using System.Diagnostics;

/*
 flow ->
	1. klient zavola DoSomething
	2. pres adapter (IDMServiceData -> IDMServiceDataInternal) do CachingService
	3. CachingService projde InMemoryCache, pak zkusi Http, pak PersistentCache

	4. pak naopak pres vrstvy zpet ke klientovi vrati vysledek

	Adapter -> v testech potrebuju logovat odkud se vzala data, ale zaroven potrebuju odstinit logovani od realnych dat
			   proto beru data skrz internal service a klient pres adapter, ktery vyfiltruje pouze realna data

	Dekorator -> CachingService (dekoruje IDMServiceData o cachovani)
 */

ServiceCollection services = new ServiceCollection();
IServiceProvider serviceProvider;
IDateTimeProvider dateTimeProvider;
FakeIDMServiceData fakeIdmService;
ISomeIDMService decorator;
int inMemoryExpirationTime = 30;
int persistentExpirationTime = 24;
SomeClient client;

void ConfigureTestServices(IServiceCollection services)
{
	// fake provider abych mohl menit cas
	services.AddSingleton<IDateTimeProvider, FakeDateTimeProvider>();

	services.AddSingleton<ISomeInMemoryCache>(sp =>
		new InMemoryCache(
			TimeSpan.FromMinutes(inMemoryExpirationTime),
			sp.GetRequiredService<IDateTimeProvider>()));

	services.AddSingleton<ISomePersistentCache>(sp =>
		new PersistentCache(
			"Data Source=:memory:;",
			TimeSpan.FromHours(persistentExpirationTime),
			sp.GetRequiredService<IDateTimeProvider>()));

	// pristup primo k service abych mohl shodit server
	services.AddSingleton<FakeIDMServiceData>();

	// interni cachovaci service
	services.AddSingleton<ISomeIDMServiceInternal>(sp =>
		new CachingService(
			sp.GetRequiredService<FakeIDMServiceData>(),
			sp.GetRequiredService<ISomeInMemoryCache>(),
			sp.GetRequiredService<ISomePersistentCache>()));

	// adapter z internal dat na string
	services.AddTransient<ISomeIDMService>(sp =>
		new IDMServiceAdapter(
			sp.GetRequiredService<ISomeIDMServiceInternal>()));
}

void OnInit()
{
	var services = new ServiceCollection();
	ConfigureTestServices(services);

	serviceProvider = services.BuildServiceProvider();
	dateTimeProvider = serviceProvider.GetRequiredService<IDateTimeProvider>();
	fakeIdmService = serviceProvider.GetRequiredService<FakeIDMServiceData>();
	decorator = serviceProvider.GetRequiredService<ISomeIDMService>();
	client = new SomeClient(decorator);
}

// program

OnInit();

Stopwatch watch = new Stopwatch();

dateTimeProvider.Set(DateTime.Now);
Console.WriteLine("v caches nic neni -> http");
Console.WriteLine(await DoSomething());

Console.WriteLine("ted uz je nacetla cache l1 i cache l2 -> l1");
Console.WriteLine(await DoSomething());

dateTimeProvider.Set(DateTime.Now.AddHours(10));
Console.WriteLine("ted je o 10 hodin pozdeji takze se l1 cache smazala -> http");
Console.WriteLine(await DoSomething());

Console.WriteLine("po predchozim volani uz je hodnota opet v l1 -> l1");
Console.WriteLine(await DoSomething());

dateTimeProvider.Set(DateTime.Now.AddHours(26));
Console.WriteLine("ted je o 24 hodin pozdeji takze se l1 i l2 cache smazaly -> http");
Console.WriteLine(await DoSomething());

Console.WriteLine("ted vypadl server ale data jsou v l1 -> l1");
fakeIdmService.isServerOnline = false;
Console.WriteLine(await DoSomething());

Console.WriteLine("ted vyprsela l1 a server je stale nedostupny -> l2");
dateTimeProvider.Set(DateTime.Now.AddHours(36));
Console.WriteLine(await DoSomething());

Console.WriteLine("neni v l1 ani v l2 a server je nedostupny -> chyba/null");
dateTimeProvider.Set(DateTime.Now.AddHours(60));
Console.WriteLine(await DoSomething());

async Task<string> DoSomething()
{
	watch.Restart();
	watch.Start();
	var res = await client.DoSomething();
	watch.Stop();

	return " " + res.ToString() + "\n Time: " + watch.Elapsed;
}