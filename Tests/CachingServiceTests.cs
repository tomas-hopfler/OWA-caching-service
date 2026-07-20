using Microsoft.Extensions.DependencyInjection;
using OWA.Services;
using OWA.DataTypes;
using OWA.Interfaces;

namespace OWA.Tests
{
	[TestClass]
	public class CachingServiceTests
	{
		private IServiceProvider _serviceProvider;
		private IDateTimeProvider _dateTimeProvider;
		private FakeIDMServiceData _fakeIdmService;
		private ISomeIDMServiceInternal _cachingService;
		private int inMemoryExpirationTime = 30;
		private int persistentExpirationTime = 24;

		public void ConfigureTestServices(IServiceCollection services)
		{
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

			// potrebuju pristup primo k service bez cachovani abych mohl shodit server
			services.AddSingleton<FakeIDMServiceData>();

			// staci testovat internal bez adapteru (testuju IDMService, ne klienta)
			services.AddSingleton<ISomeIDMServiceInternal>(sp =>
				new CachingService(
					sp.GetRequiredService<FakeIDMServiceData>(),
					sp.GetRequiredService<ISomeInMemoryCache>(),
					sp.GetRequiredService<ISomePersistentCache>()));
		}

		[TestInitialize]
		public void OnInit()
		{
			var services = new ServiceCollection();
			ConfigureTestServices(services);

			_serviceProvider = services.BuildServiceProvider();
			_dateTimeProvider = _serviceProvider.GetRequiredService<IDateTimeProvider>();
			_fakeIdmService = _serviceProvider.GetRequiredService<FakeIDMServiceData>();
			_cachingService = _serviceProvider.GetRequiredService<ISomeIDMServiceInternal>();
		}

		[TestMethod]
		public async Task TestIDMServiceDecorator_EmptyCaches_ServerAvailable()
		{
			_fakeIdmService.isServerOnline = true;

			var result = await _cachingService.GetDataInternal("userId");

			Assert.AreEqual("userId123", result.Value);
			Assert.AreEqual(DataSource.Http, result.Source);
		}

		[TestMethod]
		public async Task TestIDMServiceDecorator_EmptyCaches_ServerUnavailable()
		{
			_fakeIdmService.isServerOnline = false;

			var result = await _cachingService.GetDataInternal("userId");

			Assert.IsNull(result);
		}

		[TestMethod]
		public async Task TestIDMServiceDecorator_L1NotContains_L2Contains_ServerUnavailable()
		{
			// nastavim cas na ted
			_dateTimeProvider.Set(DateTime.Now);

			// zavolam GetData skrz dekorator
			await _cachingService.GetDataInternal("userId");

			// posunu cas o inMemoryExpirationTime aby doslo k vyprseni L1
			_dateTimeProvider.Set(DateTime.Now.AddMinutes(inMemoryExpirationTime));

			// uzavru spojeni se serverem, takze data jsou dostupne jen z l2
			_fakeIdmService.isServerOnline = false;

			// zavolam opet dotaz, hodnota je nyni jen v L2
			var result = await _cachingService.GetDataInternal("userId");

			Assert.AreEqual("userId123", result.Value);
			Assert.AreEqual(DataSource.L2, result.Source);
		}

		[TestMethod]
		public async Task TestIDMServiceDecorator_L1Contains_L2Contains_ServerAvailable()
		{
			_fakeIdmService.isServerOnline = true;

			// nastavim cas na ted
			_dateTimeProvider.Set(DateTime.Now);

			// zavolam GetData skrz dekorator
			await _cachingService.GetDataInternal("userId");

			// opet zavolam GetData, nyni jsou uz nactena v L1 i L2
			var result = await _cachingService.GetDataInternal("userId");

			Assert.AreEqual("userId123", result.Value);
			Assert.AreEqual(DataSource.L1, result.Source);
		}
	}
}
