using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class GamePublisher
{
    public int Id { get; set; }
    public int? GameId { get; set; }
    public int? PublisherId { get; set; }
    
    // Navigation properties
    [JsonIgnore]
    public virtual Game? Game { get; set; }
    [JsonIgnore]
    public virtual Publisher? Publisher { get; set; }
    [JsonIgnore]
    public virtual ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();
}