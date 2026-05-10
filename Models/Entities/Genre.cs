using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    [JsonIgnore]
    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}