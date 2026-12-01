namespace Packer.DTOs;

public class TripLocationSearchResult
{
    public required string Name { get; set; }
    public string? country { get; set; }
    public required string address { get; set; }
    public string? city { get; set; }
    public string? state { get; set; }
    public double latitude { get; set; }
    public double longitude { get; set; }
}
