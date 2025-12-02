using RockPaperScissors.Application.DTOs;
using RockPaperScissors.Application.Interfaces;
using RockPaperScissors.Domain.Entities;
using RockPaperScissors.Domain.Enums;

namespace RockPaperScissors.Application.Services
{
    public class GameService
    {
        private readonly IGameRepository _repository;

        public GameService(IGameRepository repository)
        {
            _repository = repository;
        }

        public async Task<GameResponse> CreateNewGameAsync(CreateGameRequest request)
        {
            // 1. Crear jugadores
            var player1 = new Player(request.Player1Name);
            var player2 = new Player(request.Player2Name);

            await _repository.CreatePlayerAsync(player1);
            await _repository.CreatePlayerAsync(player2);

            // 2. Crear juego
            var game = new Game(player1.Id, player2.Id);
            await _repository.CreateGameAsync(game);

            return await BuildGameResponseAsync(game, player1, player2);
        }

        public async Task<GameResponse> SubmitMoveAsync(Guid gameId, SubmitMoveRequest request)
        {
            if (gameId == Guid.Empty)
                throw new ArgumentException("Id del juego no proporcionado.");

            if (request == null)
                throw new ArgumentException("Solicitud de movimiento inválida.");

            if (request.PlayerId == Guid.Empty)
                throw new ArgumentException("Id del jugador no proporcionado.");

            var game = await _repository.GetGameByIdAsync(gameId);
            if (game == null)
                throw new InvalidOperationException("Juego no encontrado.");

            // Asegurar que el estado del juego esté recalculado antes de validar turnos
            game.UpdateStatusFromRounds();

            if (game.IsFinished)
                throw new InvalidOperationException("El juego ya finalizó.");

            var player = await _repository.GetPlayerByIdAsync(request.PlayerId);
            if (player == null)
                throw new InvalidOperationException("Jugador no válido.");

            // Validar turno
            if (request.PlayerId == game.Player1Id && !game.IsPlayer1Turn())
                throw new InvalidOperationException("No es el turno del Jugador 1.");

            if (request.PlayerId == game.Player2Id && !game.IsPlayer2Turn())
                throw new InvalidOperationException("No es el turno del Jugador 2.");

            // Si ya existen 3 rondas completadas, no permitir crear una cuarta
            var completedRounds = game.Rounds?.Count(r => r.Result != RoundResult.Pending) ?? 0;
            if (completedRounds >= 3)
            {
                game.UpdateStatusFromRounds();
                throw new InvalidOperationException("Se alcanzó el número máximo de 3 rondas completadas.");
            }

            // Obtener o crear ronda actual (asegurar que la "última" sea por RoundNumber)
            var currentRound = game.Rounds.OrderBy(r => r.RoundNumber).LastOrDefault();

            if (currentRound == null || currentRound.Result != RoundResult.Pending)
            {
                // Nueva ronda — usar Max para evitar duplicados 
                var nextNumber = game.Rounds.Any() ? game.Rounds.Max(r => r.RoundNumber) + 1 : 1;
                currentRound = new Round(nextNumber);
                currentRound.GameId = game.Id;
                game.AddRound(currentRound);
                _repository.AddRound(currentRound);
            }

            // Registrar movimiento
            if (request.PlayerId == game.Player1Id)
                currentRound.SetPlayer1Move(request.Move);
            else
                currentRound.SetPlayer2Move(request.Move);

            game.UpdateStatusFromRounds();

            // Guardar cambios
            await _repository.UpdateGameAsync(game);

            // Obtener jugadores para la respuesta
            var player1 = await _repository.GetPlayerByIdAsync(game.Player1Id);
            var player2 = await _repository.GetPlayerByIdAsync(game.Player2Id);

            return await BuildGameResponseAsync(game, player1!, player2!);
        }

        public async Task<GameResponse> GetGameAsync(Guid gameId)
        {
            if (gameId == Guid.Empty)
                throw new ArgumentException("Id del juego no proporcionado.");

            var game = await _repository.GetGameByIdAsync(gameId)
                ?? throw new InvalidOperationException("Juego no encontrado.");

            var player1 = await _repository.GetPlayerByIdAsync(game.Player1Id);
            var player2 = await _repository.GetPlayerByIdAsync(game.Player2Id);

            return await BuildGameResponseAsync(game, player1!, player2!);
        }

        public async Task<GameResponse> RestartGameAsync(Guid gameId)
        {
            if (gameId == Guid.Empty)
                throw new ArgumentException("Id del juego no proporcionado.");

            var game = await _repository.GetGameByIdAsync(gameId)
                ?? throw new InvalidOperationException("Juego no encontrado.");

            game.ResetRounds();
            await _repository.UpdateGameAsync(game);

            var player1 = await _repository.GetPlayerByIdAsync(game.Player1Id);
            var player2 = await _repository.GetPlayerByIdAsync(game.Player2Id);

            return await BuildGameResponseAsync(game, player1!, player2!);
        }

        private async Task<GameResponse> BuildGameResponseAsync(Game game, Player player1, Player player2)
        {
            var winnerName = game.WinnerId.HasValue
                ? (game.WinnerId == player1.Id ? player1.FullName : player2.FullName)
                : null;

            return new GameResponse
            {
                Id = game.Id,
                Player1Name = player1.FullName,
                PlayerId1 = player1.Id,
                Player2Name = player2.FullName,
                PlayerId2 = player2.Id,
                Status = game.Status,
                WinnerName = winnerName,
                IsPlayer1Turn = game.IsPlayer1Turn(),
                IsPlayer2Turn = game.IsPlayer2Turn(),
                Rounds = game.Rounds.OrderBy(r => r.RoundNumber).Select(r => new GameResponse.RoundInfo
                {
                    Number = r.RoundNumber,
                    Player1Move = r.Player1Move?.ToString(),
                    Player2Move = r.Player2Move?.ToString(),
                    Result = r.Result.ToString()
                }).ToList()
            };
        }
    }
}
