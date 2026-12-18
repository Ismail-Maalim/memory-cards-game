using System;

namespace MemoryCards.Models
{
    public class GameResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Level { get; set; }
        public int Score { get; set; }
        public int Moves { get; set; }
        public int Seconds { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
