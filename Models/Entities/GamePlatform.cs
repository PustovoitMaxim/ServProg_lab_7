using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class GamePlatform
{
    public int Id { get; set; }
    public int? GamePublisherId { get; set; }
    public int? PlatformId { get; set; }
    public int? ReleaseYear { get; set; }
    
    // Navigation properties
    [JsonIgnore]
    public virtual GamePublisher? GamePublisher { get; set; }
    [JsonIgnore]
    public virtual Platform? Platform { get; set; }
    [JsonIgnore]
    public virtual ICollection<RegionSale> RegionSales { get; set; } = new List<RegionSale>();
}