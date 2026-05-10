using Microsoft.EntityFrameworkCore;
using VideoGameAPI.Data;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Models.Entities;

namespace VideoGameAPI.Services;

public class PlatformService
{
    private readonly AppDbContext _db;
    
    public PlatformService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<PlatformDto>> GetAllAsync()
    {
        var platforms = await _db.Platforms
            .Include(p => p.GamePlatforms)
                .ThenInclude(gp => gp.GamePublisher)
                    .ThenInclude(gp => gp != null ? gp.Game : null)
            .ToListAsync();
        
        return platforms.Select(p => new PlatformDto
        {
            Id = p.Id,
            Name = p.Name,
            Games = p.GamePlatforms
                .Where(gp => gp.GamePublisher?.Game != null)
                .Select(gp => new PlatformGameInfo
                {
                    GameId = gp.GamePublisher!.Game!.Id,
                    GameName = gp.GamePublisher.Game.Name,
                    ReleaseYear = gp.ReleaseYear
                })
                .ToList()
        }).ToList();
    }
    
    public async Task<PlatformDto?> GetByIdAsync(int id)
    {
        var platform = await _db.Platforms
            .Include(p => p.GamePlatforms)
                .ThenInclude(gp => gp.GamePublisher)
                    .ThenInclude(gp => gp != null ? gp.Game : null)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (platform == null) return null;
        
        return new PlatformDto
        {
            Id = platform.Id,
            Name = platform.Name,
            Games = platform.GamePlatforms
                .Where(gp => gp.GamePublisher?.Game != null)
                .Select(gp => new PlatformGameInfo
                {
                    GameId = gp.GamePublisher!.Game!.Id,
                    GameName = gp.GamePublisher.Game.Name,
                    ReleaseYear = gp.ReleaseYear
                })
                .ToList()
        };
    }
    
    public async Task<PlatformDto> CreateAsync(CreatePlatformDto dto)
    {
        var platform = new Platform { Name = dto.Name };
        _db.Platforms.Add(platform);
        await _db.SaveChangesAsync();
        
        return new PlatformDto
        {
            Id = platform.Id,
            Name = platform.Name,
            Games = new List<PlatformGameInfo>()
        };
    }
    
    public async Task<bool> UpdateAsync(int id, UpdatePlatformDto dto)
    {
        var platform = await _db.Platforms.FindAsync(id);
        if (platform == null) return false;
        
        if (!string.IsNullOrEmpty(dto.Name))
            platform.Name = dto.Name;
        
        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        var platform = await _db.Platforms.FindAsync(id);
        if (platform == null) return false;
        
        // This will CASCADE delete related GamePlatform entries
        _db.Platforms.Remove(platform);
        await _db.SaveChangesAsync();
        return true;
    }
}