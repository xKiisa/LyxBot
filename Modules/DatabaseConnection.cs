using Microsoft.Data.Sqlite;

namespace LyxBot.Modules
{
	
    public static class DatabaseConnection
    {
        private const string ConnectionString = "Data Source=data/LyxBot.db";

        public static void Initialize()
        {
            Directory.CreateDirectory("data");
            using SqliteConnection connection = new(ConnectionString);
            connection.Open();
            using SqliteCommand command = new("CREATE TABLE IF NOT EXISTS UserBalances (UserId TEXT PRIMARY KEY, Balance INTEGER DEFAULT 0)", connection);
            command.ExecuteNonQuery();
        }
        public static async Task UpdateUserBalance(string userId, int amount)
        {
            await using SqliteConnection connection = new(ConnectionString);
            connection.Open();

            // Check if user exists
            string selectQuery = "SELECT Balance FROM UserBalances WHERE UserId = @UserId";
            await using SqliteCommand selectCommand = new(selectQuery, connection);
            selectCommand.Parameters.AddWithValue("@UserId", userId);
            object? result = selectCommand.ExecuteScalar();

            int currentBalance = result == null ? 0 : Convert.ToInt32(result);
            int newBalance = currentBalance + amount;

            if (newBalance < 0)
            {
                throw new InvalidOperationException("You don't have enough Lyx coins!");
            }

            string saveQuery = result == null
                ? "INSERT INTO UserBalances (UserId, Balance) VALUES (@UserId, @Balance)"
                : "UPDATE UserBalances SET Balance = @Balance WHERE UserId = @UserId";

            await using SqliteCommand saveCommand = new(saveQuery, connection);
            saveCommand.Parameters.AddWithValue("@UserId", userId);
            saveCommand.Parameters.AddWithValue("@Balance", newBalance);
            await saveCommand.ExecuteNonQueryAsync();
        }
        public static async Task<int> GetUserBalance(string userId)
        {
            await using SqliteConnection connection = new(ConnectionString);
            connection.Open();

            await using SqliteCommand command = new("SELECT Balance FROM UserBalances WHERE UserId = @UserId", connection);
            command.Parameters.AddWithValue("@UserId", userId);
            return Convert.ToInt32(await command.ExecuteScalarAsync()); // no row gives 0
        }
    }
}