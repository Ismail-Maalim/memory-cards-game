using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MemoryCards.Models;

namespace MemoryCards.Data
{
    public static class FileService
    {
        private static readonly string DataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        private static readonly string ResultsPath = Path.Combine(DataFolder, "results.csv");
        private static readonly string LastUserPath = Path.Combine(DataFolder, "last_user.txt");

        public static void AppendGameRecord(string username, GameResult result)
        {
            Directory.CreateDirectory(DataFolder);
            string line = string.Join(";",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                username,
                result.Level,
                result.Score,
                result.Moves,
                result.Seconds);
            File.AppendAllText(ResultsPath, line + Environment.NewLine, Encoding.UTF8);
        }

        public static List<string> ReadGameRecords()
        {
            if (!File.Exists(ResultsPath))
            {
                return new List<string>();
            }
            return new List<string>(File.ReadAllLines(ResultsPath, Encoding.UTF8));
        }

        public static void SaveLastUsername(string username)
        {
            Directory.CreateDirectory(DataFolder);
            File.WriteAllText(LastUserPath, username, Encoding.UTF8);
        }

        public static string LoadLastUsername()
        {
            if (!File.Exists(LastUserPath))
            {
                return string.Empty;
            }
            return File.ReadAllText(LastUserPath, Encoding.UTF8).Trim();
        }
    }
}
