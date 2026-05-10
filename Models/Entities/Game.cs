using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class Game
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? GenreId { get; set; }
    
    // Navigation properties
    [JsonIgnore]
    public virtual Genre? Genre { get; set; }
    [JsonIgnore]
    public virtual ICollection<GamePublisher> GamePublishers { get; set; } = new List<GamePublisher>();
}