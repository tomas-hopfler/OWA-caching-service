using Microsoft.Extensions.DependencyInjection;
using OWA.Interfaces;
using OWA.Services;

namespace OWA.Tests
{
	[TestClass]
	public class PersistentCacheTests
	{
		private IServiceProvider _serviceProvider;
		private ISomePersistentCache _persistentCache;
		private IDateTimeProvider _dateTimeProvider;
		private int expirationTime = 24;

		public void ConfigureTestServices(IServiceCollection services)
		{
			services.AddSingleton<IDateTimeProvider, FakeDateTimeProvider>();

			services.AddSingleton<ISomePersistentCache>(sp =>
				new PersistentCache(
					"Data Source=:memory:;",
					TimeSpan.FromHours(expirationTime),
					sp.GetRequiredService<IDateTimeProvider>()));
		}

		[TestInitialize]
		public void OnInit()
		{
			var services = new ServiceCollection();
			ConfigureTestServices(services);

			_serviceProvider = services.BuildServiceProvider();
			_persistentCache = _serviceProvider.GetRequiredService<ISomePersistentCache>();
			_dateTimeProvider = _serviceProvider.GetRequiredService<IDateTimeProvider>();
		}

		[TestMethod]
		public void TestPersistentCache_AddAndRetrieve()
		{
			_persistentCache.Add("testKey", "testValue");

			var result = _persistentCache.Get("testKey");

			Assert.AreEqual("testValue", result);
		}

		[TestMethod]
		public void TestPersistentCache_AddAndRetrieveAfterExpired()
		{
			// nastavim cas na ted
			_dateTimeProvider.Set(DateTime.Now);

			// pridam hodnotu
			_persistentCache.Add("testKey", "testValue");

			// posunu cas o 24 hodin
			_dateTimeProvider.Set(DateTime.Now.AddHours(expirationTime));

			// zkusim nacist
			var result = _persistentCache.Get("testKey");

			// value je uz expired takze null
			Assert.AreEqual(null, result);
		}

		[TestMethod]
		public void TestPersistentCache_AddClearAndTryRetrieve()
		{
			// pridam hodnoty
			_persistentCache.Add("testKey1", "testValue1");
			_persistentCache.Add("testKey2", "testValue2");
			_persistentCache.Add("testKey3", "testValue3");

			// vycistim
			_persistentCache.Clear();

			// zkusim nacist
			var result1 = _persistentCache.Get("testKey1");
			var result3 = _persistentCache.Get("testKey2");
			var result2 = _persistentCache.Get("testKey3");

			Assert.AreEqual(null, result1);
			Assert.AreEqual(null, result2);
			Assert.AreEqual(null, result3);
		}
	}
}
