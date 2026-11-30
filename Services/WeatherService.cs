using Packer.Clients;
using Packer.DTOs;

namespace Packer.Services;

public class WeatherService(IWeatherClient weatherClient)
{
    public Task<TripWeatherResponse?> GetForecastAsync(TripResponse trip, CancellationToken cancellationToken)
    {
        return weatherClient.GetForecastAsync(
            trip.Latitude, trip.Longitude, trip.ElevationFeet, trip.DateStart, trip.DateEnd, cancellationToken);
    }
}
