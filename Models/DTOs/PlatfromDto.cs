namespace VideoGameAPI.Models.DTOs;

public class PlatformDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PlatformGameInfo> Games { get; set; } = new();
}

public class PlatformGameInfo
{
    public int GameId { get; set; }
    public string GameName { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
}

public class CreatePlatformDto
{
    public string Name { get; set; } = string.Empty;
}

public class UpdatePlatformDto
{
    public string? Name { get; set; }
}