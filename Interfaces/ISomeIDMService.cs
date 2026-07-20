namespace OWA.Interfaces
{
	// rozhrani public sluzby pro ziskani dat ve formatu string
	public interface ISomeIDMService
	{
		public Task<string> GetData(string key);
	}
}
