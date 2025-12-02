using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Domain.Enums
{
    public enum RoundResult
    {
        Pending,    // Aún no han jugado los dos
        Player1,    // Jugador 1 ganó la ronda
        Player2,    // Jugador 2 ganó la ronda
        Tie         // Empate
    }
}
