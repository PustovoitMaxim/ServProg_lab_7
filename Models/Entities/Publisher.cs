namespace VideoGameAPI.Models.Entities;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public virtual ICollection<GamePublisher> GamePublishers { get; set; } = new List<GamePublisher>();
}