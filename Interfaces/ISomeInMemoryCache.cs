namespace OWA.Interfaces
{
	// rozhrani pro inmemory cache
	public interface ISomeInMemoryCache
	{
		public void Add(string key, object value);
		public void Remove(string key);
		public object Get(string key);
		public void Clear();
	}
}
