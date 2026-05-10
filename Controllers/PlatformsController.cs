using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Services;

namespace VideoGameAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatformsController : ControllerBase
{
    private readonly PlatformService _platformService;
    
    public PlatformsController(PlatformService platformService)
    {
        _platformService = platformService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var platforms = await _platformService.GetAllAsync();
        return Ok(platforms);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var platform = await _platformService.GetByIdAsync(id);
        if (platform == null) return NotFound();
        return Ok(platform);
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreatePlatformDto dto)
    {
        var platform = await _platformService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = platform.Id }, platform);
    }
    
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePlatformDto dto)
    {
        var result = await _platformService.UpdateAsync(id, dto);
        if (!result) return NotFound();
        return NoContent();
    }
    
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // This will CASCADE delete related GamePlatform entries
        var result = await _platformService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}