using OWA.Interfaces;

namespace OWA.Clients
{
	// nejaky klient (podle zadani)
	public class SomeClient(ISomeIDMService service)
	{
		public async Task<string> DoSomething()
		{
			return await service.GetData("lojza") + " zpracovano";  //nejak zpracuje data ze sluzby
		}
	}
}
