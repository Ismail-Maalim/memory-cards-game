using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MemoryCards.Data
{
    public static class Database
    {
        private const string DatabaseName = "MemoryCardsDb";

        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["MemoryCardsDb"].ConnectionString;
        }

        public static void EnsureDatabase()
        {
            CreateDatabaseIfMissing();
            EnsureSchema();
        }

        private static void CreateDatabaseIfMissing()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            builder.InitialCatalog = "master";
            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "IF DB_ID(@DatabaseName) IS NULL CREATE DATABASE [" + DatabaseName + "]";
                    command.Parameters.AddWithValue("@DatabaseName", DatabaseName);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureSchema()
        {
            using (var connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText =
                        "IF OBJECT_ID('dbo.Users', 'U') IS NULL " +
                        "CREATE TABLE dbo.Users (" +
                        "Id INT IDENTITY(1,1) PRIMARY KEY, " +
                        "Username NVARCHAR(50) NOT NULL UNIQUE, " +
                        "PasswordHash NVARCHAR(128) NOT NULL, " +
                        "CreatedAt DATETIME NOT NULL DEFAULT GETDATE()); " +
                        "IF OBJECT_ID('dbo.GameResults', 'U') IS NULL " +
                        "CREATE TABLE dbo.GameResults (" +
                        "Id INT IDENTITY(1,1) PRIMARY KEY, " +
                        "UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(Id), " +
                        "Level INT NOT NULL, " +
                        "Score INT NOT NULL, " +
                        "Moves INT NOT NULL, " +
                        "Seconds INT NOT NULL, " +
                        "PlayedAt DATETIME NOT NULL DEFAULT GETDATE());";
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
