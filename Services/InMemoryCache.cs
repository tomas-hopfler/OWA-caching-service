using OWA.Interfaces;

namespace OWA.Services
{
	// implementace cache v pameti pres slovnik (pouzil jsem vlastni implementaci abych mohl testovat s fake date time providerem)
	public class InMemoryCache : ISomeInMemoryCache
	{
		private readonly Dictionary<string, (object Value, DateTime Expiration)> _cache;
		private readonly TimeSpan _expirationTime;
		private readonly IDateTimeProvider _dateTimeProvider;

		public InMemoryCache(TimeSpan expirationTime, IDateTimeProvider dateTimeProvider)
		{
			_cache = new Dictionary<string, (object Value, DateTime Expiration)>();
			_expirationTime = expirationTime;
			_dateTimeProvider = dateTimeProvider;
		}

		public void Add(string key, object value)
		{
			var expiration = _dateTimeProvider.Now().Add(_expirationTime);
			_cache[key] = (value, expiration);
		}

		public void Remove(string key)
		{
			_cache.Remove(key);
		}

		public object Get(string key)
		{
			if (_cache.TryGetValue(key, out var entry))
			{
				if (entry.Expiration > _dateTimeProvider.Now())
				{
					return entry.Value;
				}
				else
				{
					Remove(key);
				}
			}
			return null;
		}

		public void Clear()
		{
			_cache.Clear();
		}
	}
}
