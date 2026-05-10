using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Services;

namespace VideoGameAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GameService _gameService;
    
    public GamesController(GameService gameService)
    {
        _gameService = gameService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var games = await _gameService.GetAllAsync(page, pageSize);
        return Ok(games);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var game = await _gameService.GetByIdAsync(id);
        if (game == null) return NotFound();
        return Ok(game);
    }
    
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name)
    {
        var games = await _gameService.SearchByNameAsync(name);
        return Ok(games);
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateGameDto dto)
    {
        var game = await _gameService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }
    
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateGameDto dto)
    {
        var result = await _gameService.UpdateAsync(id, dto);
        if (!result) return NotFound();
        return NoContent();
    }
    
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _gameService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
    
    [HttpGet("{gameId}/platforms")]
    public async Task<IActionResult> GetPlatforms(int gameId)
    {
        var platforms = await _gameService.GetGamePlatformsAsync(gameId);
        return Ok(platforms);
    }
    
    [Authorize]
    [HttpPost("{gameId}/platforms")]
    public async Task<IActionResult> AddPlatform(int gameId, AddGamePlatformDto dto)
    {
        var result = await _gameService.AddPlatformToGameAsync(gameId, dto);
        if (!result) return NotFound();
        return Ok();
    }
    
    [Authorize]
    [HttpDelete("platforms/{gamePlatformId}")]
    public async Task<IActionResult> RemovePlatform(int gamePlatformId)
    {
        var result = await _gameService.RemovePlatformFromGameAsync(gamePlatformId);
        if (!result) return NotFound();
        return NoContent();
    }
    
    [Authorize]
    [HttpPut("sales/{gamePlatformId}/region/{regionId}")]
    public async Task<IActionResult> UpdateSales(int gamePlatformId, int regionId, UpdateSalesDto dto)
    {
        var result = await _gameService.UpdateSalesAsync(gamePlatformId, regionId, dto.NumSales);
        if (!result) return NotFound();
        return Ok();
    }
}