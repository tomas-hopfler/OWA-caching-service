using Microsoft.Data.Sqlite;
using OWA.Interfaces;

namespace OWA.Services
{
	// implementace perzistentni cache v databazi (sqlite) momentalne pouzivam inmemory connection string abych nemusel mazat rucne
	public class PersistentCache : ISomePersistentCache
	{
		private readonly TimeSpan _expirationTime;
		private readonly SqliteConnection connection;
		private readonly IDateTimeProvider _dateTimeProvider;

		public PersistentCache(string connectionString, TimeSpan expirationTime, IDateTimeProvider dateTimeProvider)
		{
			_expirationTime = expirationTime;
			_dateTimeProvider = dateTimeProvider;

			connection = new SqliteConnection(connectionString);
			connection.Open();

			string create = "CREATE TABLE PersistentCache (Key TEXT PRIMARY KEY, Value TEXT, Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP)";
			using (var command = new SqliteCommand(create, connection))
			{
				command.ExecuteNonQuery();
			}
		}

		// prida hodnotu pokud tam jeste neni, jinak aktualizuje value a timestamp
		public void Add(string key, object value)
		{
			string sql = @"
				INSERT INTO PersistentCache (Key, Value, Timestamp)
				VALUES (@key, @value, @timestamp)
				ON CONFLICT(Key) DO UPDATE SET
					Value = excluded.Value,
					Timestamp = excluded.Timestamp;
				";

			using var command = new SqliteCommand(sql, connection);
			command.Parameters.AddWithValue("@key", key);
			command.Parameters.AddWithValue("@value", value.ToString());
			command.Parameters.AddWithValue("@timestamp", _dateTimeProvider.Now());
			command.ExecuteNonQuery();
		}

		public void Remove(string key)
		{
			string delete = "DELETE FROM PersistentCache WHERE Key = @key";
			using (var command = new SqliteCommand(delete, connection))
			{
				command.Parameters.AddWithValue("@key", key);
				command.ExecuteNonQuery();
			}
		}

		public object Get(string key)
		{
			// pred dotazem na db vymazu prosle entries
			RemoveExpiredEntries();

			string select = "SELECT Value FROM PersistentCache WHERE Key = @key";
			using (var command = new SqliteCommand(select, connection))
			{
				command.Parameters.AddWithValue("@key", key);

				using (var reader = command.ExecuteReader())
				{
					if (reader.Read())
					{
						if (reader["Value"] != null)
						{
							return reader["Value"].ToString();
						}
					}
				}
			}
			return null;
		}

		public void Clear()
		{
			string deleteAllQueries = "DELETE FROM PersistentCache WHERE true";
			using (var command = new SqliteCommand(deleteAllQueries, connection))
			{
				command.ExecuteNonQuery();
			}
		}

		private void RemoveExpiredEntries()
		{
			string deleteExpiredQuery = "DELETE FROM PersistentCache WHERE Timestamp < @expirationTime";
			using (var command = new SqliteCommand(deleteExpiredQuery, connection))
			{
				command.Parameters.AddWithValue("@expirationTime", _dateTimeProvider.Now().Add(-_expirationTime));
				command.ExecuteNonQuery();
			}
		}
	}
}