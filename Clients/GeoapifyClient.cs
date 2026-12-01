using System.Net.Http.Json;
using Packer.DTOs;

namespace Packer.Clients;

public class GeoapifyClient(HttpClient httpClient, IConfiguration configuration)
{
    public async Task<List<TripLocationSearchResult>> GetLocationsAsync(
        string address,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);

        var apiKey = configuration["GEOAPIFY_API_KEY"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("GEOAPIFY_API_KEY is required for location search.");

        var requestUri = $"v1/geocode/search?text={Uri.EscapeDataString(address.Trim())}" +
            $"&format=json&limit=5&apiKey={Uri.EscapeDataString(apiKey.Trim())}";
        var response = await httpClient.GetFromJsonAsync<GeocodingResponse>(requestUri, cancellationToken);
        if (response?.Results is not { } results)
            throw new InvalidDataException("Geoapify returned an incomplete geocoding response.");

        var locations = new List<TripLocationSearchResult>(results.Length);
        foreach (var result in results)
        {
            if (result.Lat is not { } latitude || result.Lon is not { } longitude ||
                string.IsNullOrWhiteSpace(result.Formatted))
                continue;

            locations.Add(new TripLocationSearchResult
            {
                Name = string.IsNullOrWhiteSpace(result.Name) ? result.Formatted : result.Name,
                country = result.Country,
                address = result.Formatted,
                city = result.City,
                state = result.State,
                latitude = latitude,
                longitude = longitude
            });
        }

        return locations;
    }

    private sealed record GeocodingResponse(GeocodingResult[]? Results);

    private sealed record GeocodingResult(
        string? Name, string? Country, string? Formatted, string? City, string? State, double? Lat, double? Lon);
}
