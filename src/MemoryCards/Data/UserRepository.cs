using System.Data.SqlClient;
using MemoryCards.Models;

namespace MemoryCards.Data
{
    public static class UserRepository
    {
        public static User ValidateLogin(string username, string password)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT Id, Username, PasswordHash FROM Users WHERE Username = @Username";
                    command.Parameters.AddWithValue("@Username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }
                        string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                        if (storedHash != SecurityHelper.HashPassword(password))
                        {
                            return null;
                        }
                        return new User
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Username = reader.GetString(reader.GetOrdinal("Username"))
                        };
                    }
                }
            }
        }

        public static bool UsernameExists(string username)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
                    command.Parameters.AddWithValue("@Username", username);
                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }

        public static User CreateUser(string username, string password)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "INSERT INTO Users (Username, PasswordHash) OUTPUT INSERTED.Id VALUES (@Username, @PasswordHash)";
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", SecurityHelper.HashPassword(password));
                    int id = (int)command.ExecuteScalar();
                    return new User { Id = id, Username = username };
                }
            }
        }
    }
}
