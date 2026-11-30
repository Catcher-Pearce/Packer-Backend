using Packer.DTOs;

namespace Packer.Clients;

public interface IWeatherClient
{
    Task<TripWeatherResponse?> GetForecastAsync(
        double latitude, double longitude, double? elevationFeet, DateOnly startDate, DateOnly endDate,
        CancellationToken cancellationToken);
}
