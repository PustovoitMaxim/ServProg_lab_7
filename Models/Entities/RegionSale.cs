using System.Text.Json.Serialization;

namespace VideoGameAPI.Models.Entities;

public class RegionSale
{
    public int RegionId { get; set; }
    public int GamePlatformId { get; set; }
    public decimal? NumSales { get; set; }
    
    // Navigation properties
    [JsonIgnore]
    public virtual Region? Region { get; set; }
    [JsonIgnore]
    public virtual GamePlatform? GamePlatform { get; set; }
}