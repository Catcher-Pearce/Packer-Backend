namespace Packer.DTOs;

public class WeatherEnums
{
    public enum WeatherDataType
    {
        Forecast,
        ClimateEstimate,
        Mixed
    }

    public enum WeatherCondition
    {
        Unknown,
        Clear,
        PartlyCloudy,
        Cloudy,
        Fog,
        Rain,
        Snow,
        Sleet,
        Thunderstorm
    }
}