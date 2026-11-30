namespace Packer.DTOs;

public record DailyWeatherResponse
{
    public DateOnly Date { get; init; }

    public double MinTemperature { get; init; }
    public double MaxTemperature { get; init; }

    public double MaxWindSpeed { get; init; }
    public double MaxWindGust { get; init; }

    public double? PrecipitationProbability { get; init; }
    public double Precipitation { get; init; }
    public double Snowfall { get; init; }

    public WeatherEnums.WeatherCondition Condition { get; init; }
}
