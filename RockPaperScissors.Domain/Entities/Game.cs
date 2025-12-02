using RockPaperScissors.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace RockPaperScissors.Domain.Entities
{

    public class Game
    {
        public Guid Id { get; set; }
        public Guid Player1Id { get; private set; }
        public Guid Player2Id { get; private set; }
        public GameStatus Status { get; private set; }
        public Guid? WinnerId { get; private set; }
        public List<Round> Rounds { get; set; } = new();

        private Game() { } 

        public Game(Guid player1Id, Guid player2Id)
        {
            Id = Guid.NewGuid();
            Player1Id = player1Id;
            Player2Id = player2Id;
            Status = GameStatus.Active;
            WinnerId = null;
        }

        public int GetPlayer1Wins() => Rounds.Count(r => r.Result == RoundResult.Player1);
        public int GetPlayer2Wins() => Rounds.Count(r => r.Result == RoundResult.Player2);
        public int GetCompletedRoundsCount() => Rounds.Count(r => r.Result != RoundResult.Pending);

        public bool IsFinished => Status == GameStatus.Finished;

        public void AddRound(Round round)
        {
            if (IsFinished)
                throw new InvalidOperationException("No se pueden agregar rondas a un juego terminado.");

            if (GetCompletedRoundsCount() >= 3)
                throw new InvalidOperationException("Se alcanzó el número máximo de 3 rondas completadas.");

            Rounds.Add(round);            
            UpdateStatusFromRounds();
        }

        public void UpdateStatusFromRounds()
        {
            // Recalcula el estado y el ganador a partir de los resultados actuales de las rondas (solo rondas completadas)
            var p1Wins = GetPlayer1Wins();
            var p2Wins = GetPlayer2Wins();
            var completed = GetCompletedRoundsCount();

            // Si se alcanzaron 3 rondas completadas, finalizar y determinar ganador por mayoría
            if (completed >= 3)
            {
                if (p1Wins > p2Wins)
                    WinnerId = Player1Id;
                else if (p2Wins > p1Wins)
                    WinnerId = Player2Id;
                else
                    WinnerId = null; // Empate después de 3 rondas completadas

                Status = GameStatus.Finished;
                return;
            }

            // Si no se cumple la condición de finalización
            WinnerId = null;
            Status = GameStatus.Active;
        }

        public void ResetRounds()
        {
            Rounds.Clear();
            WinnerId = null;
            Status = GameStatus.Active;
        }

        public bool IsPlayer1Turn()
        {
            if (IsFinished) return false;

            var lastRound = Rounds.OrderBy(r => r.RoundNumber).LastOrDefault();
            if (lastRound == null)
                return true; // Primera ronda → turno de P1

            if (lastRound.Result != RoundResult.Pending)
                return true; // Nueva ronda → empieza P1

            // Si la última ronda está pendiente, es turno de P2 si P1 ya movió
            return !lastRound.Player1Move.HasValue; // Si P1 no ha jugado, es su turno
        }

        public bool IsPlayer2Turn()
        {
            if (IsFinished) return false;

            var lastRound = Rounds.OrderBy(r => r.RoundNumber).LastOrDefault();
            if (lastRound == null) return false;

            return lastRound.Player1Move.HasValue && !lastRound.Player2Move.HasValue;
        }
    }


}
