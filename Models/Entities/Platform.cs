using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class Platform
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    [JsonIgnore]
    public virtual ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();
}