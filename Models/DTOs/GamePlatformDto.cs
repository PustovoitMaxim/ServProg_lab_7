namespace VideoGameAPI.Models.DTOs;

public class AddGamePlatformDto
{
    public int PlatformId { get; set; }
    public int? ReleaseYear { get; set; }
}

public class UpdateSalesDto
{
    public decimal? NumSales { get; set; }
}