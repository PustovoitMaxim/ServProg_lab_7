using Microsoft.EntityFrameworkCore; // <-- Убедитесь, что эта строка есть
using VideoGameAPI.Data;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Models.Entities;

namespace VideoGameAPI.Services;

public class GameService
{
    private readonly AppDbContext _db;
    
    public GameService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<GameDto>> GetAllAsync(int page, int pageSize)
    {
        var games = await _db.Games
            .Include(g => g.Genre)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.Publisher)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.GamePlatforms)
                    .ThenInclude(gpl => gpl.Platform)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.GamePlatforms)
                    .ThenInclude(gpl => gpl.RegionSales)
                        .ThenInclude(rs => rs.Region)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return games.Select(MapToDto).ToList();
    }
    
    public async Task<GameDto?> GetByIdAsync(int id)
    {
        var game = await _db.Games
            .Include(g => g.Genre)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.Publisher)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.GamePlatforms)
                    .ThenInclude(gpl => gpl.Platform)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.GamePlatforms)
                    .ThenInclude(gpl => gpl.RegionSales)
                        .ThenInclude(rs => rs.Region)
            .FirstOrDefaultAsync(g => g.Id == id);
        
        return game == null ? null : MapToDto(game);
    }
    
    public async Task<List<GameDto>> SearchByNameAsync(string name)
    {
        var games = await _db.Games
            .Include(g => g.Genre)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.Publisher)
            .Include(g => g.GamePublishers)
                .ThenInclude(gp => gp.GamePlatforms)
                    .ThenInclude(gpl => gpl.Platform)
            .Where(g => g.Name.ToLower().Contains(name.ToLower()))
            .Take(20)
            .ToListAsync();
        
        return games.Select(MapToDto).ToList();
    }
    
    public async Task<GameDto> CreateAsync(CreateGameDto dto)
    {
        var game = new Game
        {
            Name = dto.Name,
            GenreId = dto.GenreId
        };
        
        _db.Games.Add(game);
        await _db.SaveChangesAsync();
        
        if (dto.PublisherId.HasValue)
        {
            var gamePublisher = new GamePublisher
            {
                GameId = game.Id,
                PublisherId = dto.PublisherId
            };
            _db.GamePublishers.Add(gamePublisher);
            await _db.SaveChangesAsync();
        }
        
        return await GetByIdAsync(game.Id) ?? throw new Exception("Failed to create game");
    }
    
    public async Task<bool> UpdateAsync(int id, UpdateGameDto dto)
    {
        var game = await _db.Games.FindAsync(id);
        if (game == null) return false;
        
        if (!string.IsNullOrEmpty(dto.Name))
            game.Name = dto.Name;
        if (dto.GenreId.HasValue)
            game.GenreId = dto.GenreId;
        
        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
    // Загружаем игру со всеми связанными данными
    var game = await _db.Games
        .Include(g => g.GamePublishers)
            .ThenInclude(gp => gp.GamePlatforms)
                .ThenInclude(gpl => gpl.RegionSales)
        .FirstOrDefaultAsync(g => g.Id == id);
    
    if (game == null) return false;
    
    // Удаляем в правильном порядке (сначала дочерние, потом родительские)
    foreach (var gamePublisher in game.GamePublishers)
    {
        foreach (var gamePlatform in gamePublisher.GamePlatforms)
        {
            // Удаляем продажи по регионам
            _db.RegionSales.RemoveRange(gamePlatform.RegionSales);
        }
        // Удаляем платформы
        _db.GamePlatforms.RemoveRange(gamePublisher.GamePlatforms);
    }
    // Удаляем связки game-publisher
    _db.GamePublishers.RemoveRange(game.GamePublishers);
    // Удаляем саму игру
    _db.Games.Remove(game);
    
    await _db.SaveChangesAsync();
    return true;
    }
    public async Task<List<GamePlatformInfo>> GetGamePlatformsAsync(int gameId)
    {
        var gamePublishers = await _db.GamePublishers
            .Include(gp => gp.GamePlatforms)
                .ThenInclude(gpl => gpl.Platform)
            .Include(gp => gp.GamePlatforms)
                .ThenInclude(gpl => gpl.RegionSales)
                    .ThenInclude(rs => rs.Region)
            .Where(gp => gp.GameId == gameId)
            .ToListAsync();
        
        var platforms = new List<GamePlatformInfo>();
        
        foreach (var gp in gamePublishers)
        {
            foreach (var gpl in gp.GamePlatforms)
            {
                var sales = new Dictionary<string, decimal?>();
                foreach (var rs in gpl.RegionSales)
                {
                    sales[rs.Region?.Name ?? "Unknown"] = rs.NumSales;
                }
                
                platforms.Add(new GamePlatformInfo
                {
                    PlatformId = gpl.Platform?.Id ?? 0,
                    PlatformName = gpl.Platform?.Name ?? "Unknown",
                    ReleaseYear = gpl.ReleaseYear,
                    Sales = sales
                });
            }
        }
        
        return platforms;
    }
    
    public async Task<bool> AddPlatformToGameAsync(int gameId, AddGamePlatformDto dto)
    {
        var gamePublisher = await _db.GamePublishers
            .FirstOrDefaultAsync(gp => gp.GameId == gameId);
        
        if (gamePublisher == null) return false;
        
        var gamePlatform = new GamePlatform
        {
            GamePublisherId = gamePublisher.Id,
            PlatformId = dto.PlatformId,
            ReleaseYear = dto.ReleaseYear
        };
        
        _db.GamePlatforms.Add(gamePlatform);
        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> RemovePlatformFromGameAsync(int gamePlatformId)
    {
        var gamePlatform = await _db.GamePlatforms.FindAsync(gamePlatformId);
        if (gamePlatform == null) return false;
        
        _db.GamePlatforms.Remove(gamePlatform);
        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> UpdateSalesAsync(int gamePlatformId, int regionId, decimal? numSales)
    {
        var regionSale = await _db.RegionSales
            .FirstOrDefaultAsync(rs => rs.GamePlatformId == gamePlatformId && rs.RegionId == regionId);
        
        if (regionSale == null)
        {
            regionSale = new RegionSale
            {
                GamePlatformId = gamePlatformId,
                RegionId = regionId,
                NumSales = numSales
            };
            _db.RegionSales.Add(regionSale);
        }
        else
        {
            regionSale.NumSales = numSales;
        }
        
        await _db.SaveChangesAsync();
        return true;
    }
    
    private GameDto MapToDto(Game game)
    {
        var dto = new GameDto
        {
            Id = game.Id,
            Name = game.Name,
            Genre = game.Genre?.Name
        };
        
        var firstPublisher = game.GamePublishers?.FirstOrDefault();
        if (firstPublisher != null)
        {
            dto.Publisher = firstPublisher.Publisher?.Name;
            
            foreach (var gp in firstPublisher.GamePlatforms ?? new List<GamePlatform>())
            {
                var sales = new Dictionary<string, decimal?>();
                foreach (var rs in gp.RegionSales ?? new List<RegionSale>())
                {
                    sales[rs.Region?.Name ?? "Unknown"] = rs.NumSales;
                }
                
                dto.Platforms.Add(new GamePlatformInfo
                {
                    PlatformId = gp.Platform?.Id ?? 0,
                    PlatformName = gp.Platform?.Name ?? "Unknown",
                    ReleaseYear = gp.ReleaseYear,
                    Sales = sales
                });
            }
        }
        
        return dto;
    }
}