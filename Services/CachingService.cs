using OWA.DataTypes;
using OWA.Interfaces;

namespace OWA.Services
{
	// dedi z internal, protoze abych mohl testovat, tak vracim IDMResult a klient ocekava string -> pres adaptera pak na public sluzbu
	public class CachingService : ISomeIDMServiceInternal
	{
		private readonly ISomeIDMServiceInternal _innerService;
		private readonly ISomeInMemoryCache _inMemoryCache;
		private readonly ISomePersistentCache _persistentCache;

		public CachingService(ISomeIDMServiceInternal innerService, ISomeInMemoryCache inMemoryCache, ISomePersistentCache persistentCache)
		{
			_innerService = innerService;
			_inMemoryCache = inMemoryCache;
			_persistentCache = persistentCache;
		}

		public async Task<IDMResult> GetDataInternal(string key)
		{
			// pokud je v l1
			var fromL1 = _inMemoryCache.Get(key);
			if (fromL1 != null)
			{
				IDMResult resFromL1 = new IDMResult
				{
					Value = (string)fromL1,
					Source = DataSource.L1
				};

				return resFromL1;
			}

			// jinak zkusim dotaz na server
			try
			{
				// pokud odpovida
				var fromHttp = await _innerService.GetDataInternal(key);

				_inMemoryCache.Add(key, fromHttp.Value);
				_persistentCache.Add(key, fromHttp.Value);

				IDMResult resFromHttp = new IDMResult
				{
					Value = fromHttp.Value,
					Source = DataSource.Http
				};

				return resFromHttp;
			}
			catch
			{
				// pokud neodpovida zkusim l2
				var fromL2 = _persistentCache.Get(key);
				if (fromL2 != null)
				{
					_inMemoryCache.Add(key, fromL2);

					IDMResult resFromL2 = new IDMResult
					{
						Value = (string)fromL2,
						Source = DataSource.L2
					};

					return resFromL2;
				}

				// pokud neni nikde tak vratim null/vyjimku
				return null;
			}
		}
	}
}