using Microsoft.EntityFrameworkCore;
using VideoGameAPI.Data;
using VideoGameAPI.Models.Entities;

namespace VideoGameAPI.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    
    public AuthService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == username);
            
        if (user == null || user.Password != password)
            return null;
            
        return user;
    }
    
    public async Task<User> RegisterAsync(string username, string password, string role = "User")
    {
        var user = new User
        {
            Username = username,
            Password = password,
            Role = role
        };
        
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        
        return user;
    }
    
    public async Task<bool> UserExistsAsync(string username)
    {
        return await _db.Users.AnyAsync(u => u.Username == username);
    }
}