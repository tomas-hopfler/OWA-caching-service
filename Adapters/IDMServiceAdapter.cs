using OWA.DataTypes;
using OWA.Interfaces;

namespace OWA.Adapters
{
	// adapter z interni IDM na public
	public class IDMServiceAdapter : ISomeIDMService
	{
		private readonly ISomeIDMServiceInternal _innerService;

		public IDMServiceAdapter(ISomeIDMServiceInternal inner)
		{
			_innerService = inner;
		}

		// ziska data pomoci interni sluzby a vrati vybalenou hodnotu
		public async Task<string> GetData(string key)
		{
			IDMResult result = await _innerService.GetDataInternal(key);

			if (result != null)
			{
				return result.Value;
			}

			return null;
		}
	}
}
