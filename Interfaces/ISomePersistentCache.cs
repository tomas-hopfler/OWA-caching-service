namespace OWA.Interfaces
{
	// rozhrani pro persistent cache
	public interface ISomePersistentCache
	{
		public void Add(string key, object value);
		public void Remove(string key);
		public object Get(string key);
		public void Clear();
	}
}
