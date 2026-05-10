namespace VideoGameAPI.Models.DTOs;

public class GameDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public string? Publisher { get; set; }
    public List<GamePlatformInfo> Platforms { get; set; } = new();
}

public class GamePlatformInfo
{
    public int PlatformId { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public Dictionary<string, decimal?> Sales { get; set; } = new();
}

public class CreateGameDto
{
    public string Name { get; set; } = string.Empty;
    public int? GenreId { get; set; }
    public int? PublisherId { get; set; }
}

public class UpdateGameDto
{
    public string? Name { get; set; }
    public int? GenreId { get; set; }
    public int? PublisherId { get; set; }
}