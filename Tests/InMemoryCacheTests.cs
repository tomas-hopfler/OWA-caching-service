using Microsoft.Extensions.DependencyInjection;
using OWA.Interfaces;
using OWA.Services;

namespace OWA.Tests
{
	[TestClass]
	public class InMemoryCacheTests
	{
		private IServiceProvider _serviceProvider;
		private ISomeInMemoryCache _inMemoryCache;
		private IDateTimeProvider _dateTimeProvider;
		private int expirationTime = 30;

		public void ConfigureTestServices(IServiceCollection services)
		{
			services.AddSingleton<IDateTimeProvider, FakeDateTimeProvider>();

			services.AddSingleton<ISomeInMemoryCache>(sp =>
				new InMemoryCache(
					TimeSpan.FromMinutes(expirationTime),
					sp.GetRequiredService<IDateTimeProvider>()));
		}

		[TestInitialize]
		public void OnInit()
		{
			var services = new ServiceCollection();
			ConfigureTestServices(services);

			_serviceProvider = services.BuildServiceProvider();
			_inMemoryCache = _serviceProvider.GetRequiredService<ISomeInMemoryCache>();
			_dateTimeProvider = _serviceProvider.GetRequiredService<IDateTimeProvider>();

		}

		[TestMethod]
		public void TestInMemoryCache_AddAndRetrieve()
		{
			_inMemoryCache.Add("testKey", "testValue");

			var result = _inMemoryCache.Get("testKey");
			Assert.AreEqual("testValue", result);
		}

		[TestMethod]
		public void TestInMemoryCache_AddAndTryRetrieveAfterExpired()
		{
			// nastavim cas na ted
			_dateTimeProvider.Set(DateTime.Now);

			// pridam hodnotu
			_inMemoryCache.Add("testKey", "testValue");

			// posunu cas o 30 minut
			_dateTimeProvider.Set(DateTime.Now.AddMinutes(expirationTime));

			// zkusim nacist
			var result = _inMemoryCache.Get("testKey");

			// value je uz expired takze null
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TestInMemoryCache_AddClearAndTryRetrieve()
		{
			// pridam hodnoty
			_inMemoryCache.Add("testKey1", "testValue1");
			_inMemoryCache.Add("testKey2", "testValue2");
			_inMemoryCache.Add("testKey3", "testValue3");

			// vycistim
			_inMemoryCache.Clear();

			// zkusim nacist
			var result1 = _inMemoryCache.Get("testKey1");
			var result3 = _inMemoryCache.Get("testKey2");
			var result2 = _inMemoryCache.Get("testKey3");

			Assert.IsNull(result1);
			Assert.IsNull(result2);
			Assert.IsNull(result3);
		}
	}
}
