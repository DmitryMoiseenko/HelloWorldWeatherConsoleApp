using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace HelloWorld;

public class WeatherService(HttpClient httpClient)
{
    private const string WeatherApiUrl = "https://api.open-meteo.com/v1/forecast";
    private const string CurrentFields = "temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m";

    /// <summary>
    /// Fetches the current weather conditions for the given location.
    /// </summary>
    public async Task<WeatherData?> GetCurrentWeatherAsync(Location location)
    {
        var url = $"{WeatherApiUrl}?latitude={location.Latitude}&longitude={location.Longitude}&current={CurrentFields}";
        var response = await httpClient.GetFromJsonAsync<WeatherApiResponse>(url);

        if (response?.Current is null)
        {
            return null;
        }

        return new WeatherData(
            TemperatureCelsius: response.Current.Temperature,
            HumidityPercent: response.Current.Humidity,
            WindSpeedKmh: response.Current.WindSpeed,
            Conditions: DescribeWeatherCode(response.Current.WeatherCode));
    }

    private static string DescribeWeatherCode(int code) => code switch
    {
        0      => "Clear sky",
        1      => "Mainly clear",
        2      => "Partly cloudy",
        3      => "Overcast",
        45 or 48                 => "Foggy",
        51 or 53 or 55           => "Drizzle",
        61 or 63 or 65           => "Rain",
        71 or 73 or 75           => "Snow",
        80 or 81 or 82           => "Rain showers",
        95                       => "Thunderstorm",
        96 or 99                 => "Thunderstorm with hail",
        _                        => "Unknown"
    };
}

file record WeatherApiResponse(CurrentConditions? Current);

file record CurrentConditions(
    [property: JsonPropertyName("temperature_2m")]       double Temperature,
    [property: JsonPropertyName("relative_humidity_2m")] int    Humidity,
    [property: JsonPropertyName("weather_code")]         int    WeatherCode,
    [property: JsonPropertyName("wind_speed_10m")]       double WindSpeed);
