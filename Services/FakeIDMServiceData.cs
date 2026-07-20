using OWA.DataTypes;
using OWA.Interfaces;

namespace OWA.Services
{
	// abych mohl testovat pripady kdy vypadne server
	public class FakeIDMServiceData : ISomeIDMServiceInternal
	{
		public bool isServerOnline = true;
		public async Task<IDMResult> GetDataInternal(string key)
		{
			await Task.Delay(100);  // ve skutecnosti volani sluzby prostrednictvim HTTP

			if(isServerOnline)
			{
				IDMResult idmResult = new IDMResult
				{
					Value = key + "123",
					Source = DataSource.Http
				};

				return idmResult;
			}
			else
			{
				throw new HttpRequestException("Service unavailable");
			}
		}
	}
}
