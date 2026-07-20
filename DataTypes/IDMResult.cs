namespace OWA.DataTypes
{
	// trida datoveho typu ktery krome navratovych dat obsahuje i priznak odkud data pochazeji
	public class IDMResult
	{
		public string Value { get; init; }
		public DataSource Source { get; init; }

		public override string ToString()
		{
			return "Value: " + Value + "Source: " + Source;
		}
	}

	public enum DataSource
	{
		L1,
		L2,
		Http
	}
}
