using System.ComponentModel.DataAnnotations;

namespace Packer.DTOs;

public class EditTripRequest
{
    public string? Name { get; init; }
    public DateOnly? DateStart { get; init; }
    public DateOnly? DateEnd { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }

    [Range(-90d, 90d)]
    public double? Latitude { get; init; }

    [Range(-180d, 180d)]
    public double? Longitude { get; init; }

    private readonly double? elevationFeet;

    public double? ElevationFeet
    {
        get => elevationFeet;
        init
        {
            elevationFeet = value;
            HasElevationFeet = true;
        }
    }

    internal bool HasElevationFeet { get; private init; }
}
