using OWA.DataTypes;

namespace OWA.Interfaces
{
	// rozhrani interni sluzby pro ziskani dat ve formatu IDMResult
	public interface ISomeIDMServiceInternal
	{
		public Task<IDMResult> GetDataInternal(string key);
	}
}
