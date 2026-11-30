using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Packer.DTOs;
using static Packer.DTOs.WeatherEnums;

namespace Packer.Clients;

public class OpenMeteoClient(HttpClient httpClient) : IWeatherClient
{
    private const string DailyVariables =
        "temperature_2m_min,temperature_2m_max,wind_speed_10m_max,wind_gusts_10m_max," +
        "precipitation_probability_max,precipitation_sum,snowfall_sum,weather_code";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task<TripWeatherResponse?> GetForecastAsync(
        double latitude, double longitude, double? elevationFeet, DateOnly startDate, DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var requestUri = FormattableString.Invariant($"v1/forecast?latitude={latitude}&longitude={longitude}");
        requestUri += $"&daily={DailyVariables}&temperature_unit=fahrenheit&wind_speed_unit=mph" +
            "&precipitation_unit=inch&timezone=auto&forecast_days=16";
        if (elevationFeet is { } elevation)
            requestUri += FormattableString.Invariant($"&elevation={elevation * 0.3048}");

        var forecast = await httpClient.GetFromJsonAsync<ForecastPayload>(requestUri, JsonOptions, cancellationToken);
        if (forecast?.Daily is not { } daily || forecast.Elevation is not { } elevationMeters ||
            daily.Time is null || daily.Temperature2mMin is null || daily.Temperature2mMax is null ||
            daily.WindSpeed10mMax is null || daily.WindGusts10mMax is null ||
            daily.PrecipitationSum is null || daily.SnowfallSum is null)
            throw new InvalidDataException("Open-Meteo returned an incomplete forecast.");

        var days = new List<DailyWeatherResponse>();
        for (var index = 0; index < daily.Time.Length; index++)
        {
            var date = daily.Time[index];
            if (date < startDate || date > endDate)
                continue;

            if (daily.Temperature2mMin.ElementAtOrDefault(index) is not { } min ||
                daily.Temperature2mMax.ElementAtOrDefault(index) is not { } max ||
                daily.WindSpeed10mMax.ElementAtOrDefault(index) is not { } wind ||
                daily.WindGusts10mMax.ElementAtOrDefault(index) is not { } gust ||
                daily.PrecipitationSum.ElementAtOrDefault(index) is not { } precipitation ||
                daily.SnowfallSum.ElementAtOrDefault(index) is not { } snowfall)
                continue;

            days.Add(new DailyWeatherResponse
            {
                Date = date,
                MinTemperature = min,
                MaxTemperature = max,
                MaxWindSpeed = wind,
                MaxWindGust = gust,
                PrecipitationProbability = daily.PrecipitationProbabilityMax?.ElementAtOrDefault(index),
                Precipitation = precipitation,
                Snowfall = snowfall,
                Condition = ToCondition(daily.WeatherCode?.ElementAtOrDefault(index))
            });
        }

        if (days.Count == 0)
            return null;

        return new TripWeatherResponse
        {
            DataType = WeatherDataType.Forecast,
            ElevationMeters = elevationMeters,
            MinTemperature = days.Min(day => day.MinTemperature),
            MaxTemperature = days.Max(day => day.MaxTemperature),
            MaxWindSpeed = days.Max(day => day.MaxWindSpeed),
            MaxWindGust = days.Max(day => day.MaxWindGust),
            MaxPrecipitationProbability = days.Max(day => day.PrecipitationProbability),
            TotalPrecipitation = days.Sum(day => day.Precipitation),
            UpdatedAt = DateTimeOffset.UtcNow,
            Days = days
        };
    }

    private static WeatherCondition ToCondition(int? weatherCode) => weatherCode switch
    {
        0 => WeatherCondition.Clear,
        1 or 2 => WeatherCondition.PartlyCloudy,
        3 => WeatherCondition.Cloudy,
        45 or 48 => WeatherCondition.Fog,
        51 or 53 or 55 or 61 or 63 or 65 or 80 or 81 or 82 => WeatherCondition.Rain,
        56 or 57 or 66 or 67 => WeatherCondition.Sleet,
        71 or 73 or 75 or 77 or 85 or 86 => WeatherCondition.Snow,
        95 or 96 or 99 => WeatherCondition.Thunderstorm,
        _ => WeatherCondition.Unknown
    };

    private sealed record ForecastPayload(double? Elevation, DailyForecast? Daily);

    private sealed record DailyForecast
    {
        public required DateOnly[] Time { get; init; }
        [JsonPropertyName("temperature_2m_min")]
        public required double?[] Temperature2mMin { get; init; }
        [JsonPropertyName("temperature_2m_max")]
        public required double?[] Temperature2mMax { get; init; }
        [JsonPropertyName("wind_speed_10m_max")]
        public required double?[] WindSpeed10mMax { get; init; }
        [JsonPropertyName("wind_gusts_10m_max")]
        public required double?[] WindGusts10mMax { get; init; }
        public double?[]? PrecipitationProbabilityMax { get; init; }
        public required double?[] PrecipitationSum { get; init; }
        public required double?[] SnowfallSum { get; init; }
        public int?[]? WeatherCode { get; init; }
    }
}
