namespace Packer.DTOs;

public record TripWeatherResponse
{
    public WeatherEnums.WeatherDataType DataType { get; init; }

    public double ElevationMeters { get; init; }

    public double MinTemperature { get; init; }
    public double MaxTemperature { get; init; }

    public double MaxWindSpeed { get; init; }
    public double MaxWindGust { get; init; }

    public double? MaxPrecipitationProbability { get; init; }
    public double TotalPrecipitation { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }

    public List<DailyWeatherResponse> Days { get; init; } = [];
}
