using OWA.Interfaces;

namespace OWA.Services
{
	// poskytovatel casu pro testy
	public class FakeDateTimeProvider : IDateTimeProvider
	{
		private DateTime _currentTime;

		public FakeDateTimeProvider()
		{
			_currentTime = DateTime.Now;
		}

		public DateTime Now()
		{
			return _currentTime;
		}

		public void Set(DateTime newTime)
		{
			_currentTime = newTime;
		}
	}
}
