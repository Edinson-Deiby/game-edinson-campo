using Microsoft.EntityFrameworkCore;
using RockPaperScissors.Application.Exceptions;
using RockPaperScissors.Application.Interfaces;
using RockPaperScissors.Domain.Entities;
using RockPaperScissors.Domain.Enums;
using RockPaperScissors.Infrastructure.Persistence;
using System.Linq;

public class GameRepository : IGameRepository
{
    private readonly ApplicationDbContext _context;

    public GameRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Player> CreatePlayerAsync(Player player)
    {
        try
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return player;
        }
        catch (DbUpdateException ex) when (IsDuplicateKeyError(ex))
        {
            throw new InfrastructureException("Ya existe un jugador con este ID.", ex);
        }
        catch (Exception ex)
        {
            throw new InfrastructureException("Error al crear el jugador.", ex);
        }
    }

    public async Task<Game> CreateGameAsync(Game game)
    {
        try
        {
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }
        catch (DbUpdateException ex) when (IsDuplicateKeyError(ex))
        {
            throw new InfrastructureException("Ya existe un juego con este ID.", ex);
        }
        catch (Exception ex)
        {
            throw new InfrastructureException("Error al crear el juego.", ex);
        }
    }

    public async Task<Game?> GetGameByIdAsync(Guid id)
    {
        try
        {
            // Cargar rondas ordenadas por RoundNumber para evitar ambigüedades
            return await _context.Games
                .Where(g => g.Id == id)
                .Include(g => g.Rounds.OrderBy(r => r.RoundNumber))
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            throw new InfrastructureException($"Error al obtener el juego con ID {id}.", ex);
        }
    }

    public async Task<Player?> GetPlayerByIdAsync(Guid id)
    {
        try
        {
            return await _context.Players.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new InfrastructureException($"Error al obtener el jugador con ID {id}.", ex);
        }
    }

    public async Task<Game> UpdateGameAsync(Game game)
    {
        try
        {

            // Asegura que EF Core sepa el estado de cada ronda
            foreach (var round in game.Rounds)
            {
                var entry = _context.Entry(round);

                if (entry.State == EntityState.Detached)
                {
                    // No está siendo rastreada por el contexto → añadirla
                    _context.Rounds.Add(round);
                }
                else if (entry.State == EntityState.Added)
                {
                    // Ya fue marcada como nueva (por ejemplo, AddRound) → dejarla como Added
                }
                else
                {
                    // Para estados como Unchanged/Modified → marcar como Modified
                    entry.State = EntityState.Modified;
                }
            }

            // Marcar el juego como modificado
            _context.Entry(game).State = EntityState.Modified;
            //_context.Games.Update(game);
            await _context.SaveChangesAsync();
            return game;
        }
        catch (InvalidOperationException ex)
        {
            throw new InfrastructureException("El juego no está siendo rastreado por el contexto.", ex);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InfrastructureException("Otro usuario modificó el juego simultáneamente.", ex);
        }
        catch (DbUpdateException ex) when (IsForeignKeyError(ex))
        {
            throw new InfrastructureException("Uno de los jugadores referenciados no existe.", ex);
        }
        catch (Exception ex)
        {
            throw new InfrastructureException("Error al actualizar el juego.", ex);
        }
    }

    // === Helpers para detectar tipos de errores de SQL Server ===

    private bool IsDuplicateKeyError(DbUpdateException ex)
    {
        // En SQL Server, error 2627 = violación de clave única
        return ex.InnerException?.Message.Contains("2627") == true;
    }

    private bool IsForeignKeyError(DbUpdateException ex)
    {
        // En SQL Server, error 547 = violación de clave foránea
        return ex.InnerException?.Message.Contains("547") == true;
    }

    public void AddRound(Round round)
    {
        // Verificar en la base de datos el número de rondas completadas para prevenir condiciones de carrera
        var completed = _context.Rounds
            .Where(r => r.GameId == round.GameId && r.Result != RoundResult.Pending)
            .Count();

        if (completed >= 3)
            throw new InfrastructureException("Se alcanzó el número máximo de 3 rondas completadas. No se puede crear una nueva ronda.");

        _context.Rounds.Add(round); // ← Esto le dice a EF: "es nueva → INSERT"
    }
}