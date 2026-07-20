namespace OWA.Interfaces
{
	// rozhrani pro poskytovatele casu
	public interface IDateTimeProvider
	{
		public DateTime Now();

		public void Set(DateTime dateTime);
	}
}
