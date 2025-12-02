using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Application.DTOs
{
    public class CreateGameRequest
    {
        public string Player1Name { get; set; } = string.Empty;
        public string Player2Name { get; set; } = string.Empty;
    }
}
