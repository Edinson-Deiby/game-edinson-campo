using Microsoft.AspNetCore.Mvc;
using RockPaperScissors.Application.DTOs;
using RockPaperScissors.Application.Services;
using RockPaperScissors.Application.Exceptions;

namespace GameApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly GameService _gameService;

        public GamesController(GameService gameService)
        {
            _gameService = gameService;
        }

        [HttpPost]
        public async Task<ActionResult<GameResponse>> CreateGame(CreateGameRequest request)
        {
            try
            {
                var response = await _gameService.CreateNewGameAsync(request);
                return CreatedAtAction(nameof(GetGame), new { id = response.Id }, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InfrastructureException ex)
            {                
                return StatusCode(500, new { error = "Error temporal en el servidor. Intente nuevamente." });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GameResponse>> GetGame(Guid id)
        {
            try
            {
                var response = await _gameService.GetGameAsync(id);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InfrastructureException ex)
            {
                return StatusCode(500, new { error = "No se pudo recuperar el juego. Intente más tarde." });
            }
        }

        
        [HttpPost("{id:guid}/moves")]
        public async Task<ActionResult<GameResponse>> SubmitMove(Guid id, [FromBody] SubmitMoveRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { error = "Solicitud de movimiento inválida." });

                var response = await _gameService.SubmitMoveAsync(id, request);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InfrastructureException ex)
            {
                return StatusCode(500, new { error = "Error al guardar el movimiento. Intente nuevamente." });
            }
        }

        // Reiniciar las rondas del juego (misma partida: mismos jugadores, se limpia el historial)
        [HttpPost("{id:guid}/restart")]
        [HttpPost("{id:guid}/playagain")]
        public async Task<ActionResult<GameResponse>> RestartGame(Guid id)
        {
            try
            {
                var response = await _gameService.RestartGameAsync(id);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InfrastructureException ex)
            {
                return StatusCode(500, new { error = "No se pudo reiniciar el juego. Intente nuevamente." });
            }
        }

    }
}
