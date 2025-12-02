using RockPaperScissors.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Application.DTOs
{
    public class GameResponse
    {
        public Guid Id { get; set; }
        public string Player1Name { get; set; } = string.Empty;
        public Guid PlayerId1 { get; set; }
        public string Player2Name { get; set; } = string.Empty;
        public Guid PlayerId2 { get; set; }
        public GameStatus Status { get; set; }
        public string? WinnerName { get; set; } // null si no hay ganador
        public bool IsPlayer1Turn { get; set; }
        public bool IsPlayer2Turn { get; set; }

        public List<RoundInfo> Rounds { get; set; } = new();

        public class RoundInfo
        {
            public int Number { get; set; }
            public string? Player1Move { get; set; }
            public string? Player2Move { get; set; }
            public string Result { get; set; } = "Pending"; // "Player1", "Player2", "Tie", "Pending"
        }
    }
}
