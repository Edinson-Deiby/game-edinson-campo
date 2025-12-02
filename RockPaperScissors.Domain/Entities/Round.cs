using RockPaperScissors.Domain.Enums;

namespace RockPaperScissors.Domain.Entities
{
    public class Round
    {
        public Guid Id { get; set; } // Identificador único de la ronda
        public Guid GameId { get; set; } // Clave foránea: a qué juego pertenece
        public int RoundNumber { get; private set; }
        public Move? Player1Move { get; private set; }
        public Move? Player2Move { get; private set; }
        public RoundResult Result { get; private set; }

        private Round() { } 

        public Round(int number)
        {
            Id = Guid.NewGuid(); // Generamos un ID único al crear la ronda
            RoundNumber = number;
            Result = RoundResult.Pending;
        }

        public void SetPlayer1Move(Move move)
        {
            if (Player1Move.HasValue)
                throw new InvalidOperationException("El Jugador 1 ya realizó su movimiento.");

            Player1Move = move;
            UpdateResult();
        }

        public void SetPlayer2Move(Move move)
        {
            if (!Player1Move.HasValue)
                throw new InvalidOperationException("El Jugador 1 debe mover primero.");

            if (Player2Move.HasValue)
                throw new InvalidOperationException("El Jugador 2 ya realizó su movimiento.");

            Player2Move = move;
            UpdateResult();
        }

        private void UpdateResult()
        {
            if (!Player1Move.HasValue || !Player2Move.HasValue)
            {
                Result = RoundResult.Pending;
                return;
            }

            var p1 = Player1Move.Value;
            var p2 = Player2Move.Value;

            if (p1 == p2)
            {
                Result = RoundResult.Tie;
            }
            else if ((p1 == Move.Rock && p2 == Move.Scissors) ||
                     (p1 == Move.Scissors && p2 == Move.Paper) ||
                     (p1 == Move.Paper && p2 == Move.Rock))
            {
                Result = RoundResult.Player1;
            }
            else
            {
                Result = RoundResult.Player2;
            }
        }
    }
}
