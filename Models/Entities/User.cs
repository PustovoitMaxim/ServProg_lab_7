using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGameAPI.Models.Entities;

[Table("users", Schema = "video_games")]
public class User
{
    [Column("id")]
    public int Id { get; set; }
    
    [Column("username")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [Column("password")]
    [MaxLength(255)]
    public string Password { get; set; } = string.Empty;
    
    [Column("role")]
    [MaxLength(20)]
    public string Role { get; set; } = "User";
}