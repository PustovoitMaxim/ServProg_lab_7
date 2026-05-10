namespace VideoGameAPI.Models.Entities;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public virtual ICollection<RegionSale> RegionSales { get; set; } = new List<RegionSale>();
}