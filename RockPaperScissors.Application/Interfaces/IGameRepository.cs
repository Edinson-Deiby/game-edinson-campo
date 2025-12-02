using RockPaperScissors.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Application.Interfaces
{

    public interface IGameRepository
    {
        Task<Game> CreateGameAsync(Game game);
        Task<Player> CreatePlayerAsync(Player player);
        Task<Game?> GetGameByIdAsync(Guid id);
        Task<Game> UpdateGameAsync(Game game);
        Task<Player?> GetPlayerByIdAsync(Guid id);
        void AddRound(Round round);
    }

}
