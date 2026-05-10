using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VideoGameAPI.Data;
using VideoGameAPI.Models.DTOs;

namespace VideoGameAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _dbContext;
    private readonly ILogger<AuthController> _logger;
    
    public AuthController(IConfiguration configuration, AppDbContext dbContext, ILogger<AuthController> logger)
    {
        _configuration = configuration;
        _dbContext = dbContext;
        _logger = logger;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            _logger.LogInformation($"Login attempt: {dto.Username}");
            
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);
            
            if (user == null || user.Password != dto.Password)
            {
                _logger.LogWarning($"Login failed for {dto.Username}");
                return Unauthorized(new { message = "Invalid username or password" });
            }
            
            var token = GenerateJwtToken(user);
            
            _logger.LogInformation($"User {user.Username} logged in successfully");
            
            // Возвращаем токен как строку, а не объект
            return Ok(new { token, username = user.Username, role = user.Role });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login error");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
    
    private string GenerateJwtToken(Models.Entities.User user)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];
        
        if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(jwtIssuer) || string.IsNullOrEmpty(jwtAudience))
        {
            throw new InvalidOperationException("JWT configuration is incomplete");
        }
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("username", user.Username)
        };
        
        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}