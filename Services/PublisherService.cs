using Microsoft.EntityFrameworkCore;
using VideoGameAPI.Data;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Models.Entities;

namespace VideoGameAPI.Services;

public class PublisherService
{
    private readonly AppDbContext _db;
    
    public PublisherService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<PublisherDto>> GetAllAsync()
    {
        var publishers = await _db.Publishers
            .Include(p => p.GamePublishers)
                .ThenInclude(gp => gp.Game)
            .ToListAsync();
        
        return publishers.Select(p => new PublisherDto
        {
            Id = p.Id,
            Name = p.Name,
            Games = p.GamePublishers
                .Where(gp => gp.Game != null)
                .Select(gp => gp.Game!.Name)
                .ToList()
        }).ToList();
    }
    
    public async Task<PublisherDto?> GetByIdAsync(int id)
    {
        var publisher = await _db.Publishers
            .Include(p => p.GamePublishers)
                .ThenInclude(gp => gp.Game)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (publisher == null) return null;
        
        return new PublisherDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            Games = publisher.GamePublishers
                .Where(gp => gp.Game != null)
                .Select(gp => gp.Game!.Name)
                .ToList()
        };
    }
    
    public async Task<PublisherDto> CreateAsync(CreatePublisherDto dto)
    {
        var publisher = new Publisher { Name = dto.Name };
        _db.Publishers.Add(publisher);
        await _db.SaveChangesAsync();
        
        return new PublisherDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            Games = new List<string>()
        };
    }
    
    public async Task<bool> UpdateAsync(int id, UpdatePublisherDto dto)
    {
        var publisher = await _db.Publishers.FindAsync(id);
        if (publisher == null) return false;
        
        if (!string.IsNullOrEmpty(dto.Name))
            publisher.Name = dto.Name;
        
        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        var publisher = await _db.Publishers.FindAsync(id);
        if (publisher == null) return false;
        
        // This will set PublisherId to NULL in GamePublisher table
        _db.Publishers.Remove(publisher);
        await _db.SaveChangesAsync();
        return true;
    }
}