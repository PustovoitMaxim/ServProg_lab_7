namespace VideoGameAPI.Models.DTOs;

public class PublisherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> Games { get; set; } = new();
}

public class CreatePublisherDto
{
    public string Name { get; set; } = string.Empty;
}

public class UpdatePublisherDto
{
    public string? Name { get; set; }
}