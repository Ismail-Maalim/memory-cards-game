using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MemoryCards.Models;

namespace MemoryCards.Data
{
    public static class GameRepository
    {
        public static void AddResult(GameResult result)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO GameResults (UserId, Level, Score, Moves, Seconds, PlayedAt) " +
                        "VALUES (@UserId, @Level, @Score, @Moves, @Seconds, @PlayedAt)";
                    command.Parameters.AddWithValue("@UserId", result.UserId);
                    command.Parameters.AddWithValue("@Level", result.Level);
                    command.Parameters.AddWithValue("@Score", result.Score);
                    command.Parameters.AddWithValue("@Moves", result.Moves);
                    command.Parameters.AddWithValue("@Seconds", result.Seconds);
                    command.Parameters.AddWithValue("@PlayedAt", result.PlayedAt);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<GameResult> GetRecentResults(User user, int count)
        {
            var results = new List<GameResult>();
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT TOP (@Count) Id, Level, Score, Moves, Seconds, PlayedAt " +
                        "FROM GameResults WHERE UserId = @UserId ORDER BY PlayedAt DESC";
                    command.Parameters.AddWithValue("@Count", count);
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new GameResult
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Level = reader.GetInt32(reader.GetOrdinal("Level")),
                                Score = reader.GetInt32(reader.GetOrdinal("Score")),
                                Moves = reader.GetInt32(reader.GetOrdinal("Moves")),
                                Seconds = reader.GetInt32(reader.GetOrdinal("Seconds")),
                                PlayedAt = reader.GetDateTime(reader.GetOrdinal("PlayedAt"))
                            });
                        }
                    }
                }
            }
            return results;
        }

        public static int GetBestScore(User user)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT ISNULL(MAX(Score), 0) FROM GameResults WHERE UserId = @UserId";
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    return (int)command.ExecuteScalar();
                }
            }
        }

        public static double GetAverageScore(User user)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT ISNULL(AVG(CAST(Score AS FLOAT)), 0) FROM GameResults WHERE UserId = @UserId";
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    return Convert.ToDouble(command.ExecuteScalar());
                }
            }
        }

        public static int GetGamesPlayed(User user)
        {
            using (var connection = new SqlConnection(Database.GetConnectionString()))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT COUNT(1) FROM GameResults WHERE UserId = @UserId";
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}
