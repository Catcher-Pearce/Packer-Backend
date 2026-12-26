using System.Text.Json.Serialization;

namespace Packer.DTOs;

public record TripResponse(
    Guid Id,
    int UserId,
    string Name,
    DateOnly DateStart,
    DateOnly DateEnd,
    string Location,
    double Latitude,
    double Longitude,
    double? ElevationFeet,
    long Version,
    [property: JsonPropertyName("created_at")] DateTimeOffset CreatedAt,
    [property: JsonPropertyName("updated_at")] DateTimeOffset UpdatedAt);
