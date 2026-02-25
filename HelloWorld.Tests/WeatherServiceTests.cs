namespace HelloWorld.Tests;

public class WeatherServiceTests
{
    private static readonly Location TestLocation = new("London", 51.5, -0.12);

    private static string BuildWeatherJson(double temperature, int humidity, int weatherCode, double windSpeed) => $$"""
        {
          "current": {
            "temperature_2m": {{temperature}},
            "relative_humidity_2m": {{humidity}},
            "weather_code": {{weatherCode}},
            "wind_speed_10m": {{windSpeed}}
          }
        }
        """;

    // -------------------------------------------------------------------------
    // GetCurrentWeatherAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task GetCurrentWeatherAsync_ReturnsWeatherData_WhenApiResponds()
    {
        var json = BuildWeatherJson(temperature: 15.5, humidity: 70, weatherCode: 0, windSpeed: 12.3);

        var service = new WeatherService(FakeHttpMessageHandler.CreateClient(json));

        var weather = await service.GetCurrentWeatherAsync(TestLocation);

        Assert.NotNull(weather);
        Assert.Equal(15.5, weather.TemperatureCelsius);
        Assert.Equal(70, weather.HumidityPercent);
        Assert.Equal(12.3, weather.WindSpeedKmh);
        Assert.Equal("Clear sky", weather.Conditions);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_ReturnsNull_WhenCurrentConditionsAreMissing()
    {
        var json = """{}""";

        var service = new WeatherService(FakeHttpMessageHandler.CreateClient(json));

        var weather = await service.GetCurrentWeatherAsync(TestLocation);

        Assert.Null(weather);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_IncludesCoordinatesInRequestUrl()
    {
        var json = BuildWeatherJson(10, 50, 1, 5);
        var location = new Location("Paris", 48.85, 2.35);
        HttpRequestMessage? capturedRequest = null;

        var client = FakeHttpMessageHandler.CreateClient(request =>
        {
            capturedRequest = request;
            return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };
        });

        var service = new WeatherService(client);
        await service.GetCurrentWeatherAsync(location);

        Assert.NotNull(capturedRequest);
        Assert.Contains("latitude=48.85", capturedRequest.RequestUri!.Query);
        Assert.Contains("longitude=2.35", capturedRequest.RequestUri!.Query);
    }

    // -------------------------------------------------------------------------
    // Weather code descriptions (tested via GetCurrentWeatherAsync)
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(0,  "Clear sky")]
    [InlineData(1,  "Mainly clear")]
    [InlineData(2,  "Partly cloudy")]
    [InlineData(3,  "Overcast")]
    [InlineData(45, "Foggy")]
    [InlineData(48, "Foggy")]
    [InlineData(51, "Drizzle")]
    [InlineData(53, "Drizzle")]
    [InlineData(55, "Drizzle")]
    [InlineData(61, "Rain")]
    [InlineData(63, "Rain")]
    [InlineData(65, "Rain")]
    [InlineData(71, "Snow")]
    [InlineData(73, "Snow")]
    [InlineData(75, "Snow")]
    [InlineData(80, "Rain showers")]
    [InlineData(81, "Rain showers")]
    [InlineData(82, "Rain showers")]
    [InlineData(95, "Thunderstorm")]
    [InlineData(96, "Thunderstorm with hail")]
    [InlineData(99, "Thunderstorm with hail")]
    [InlineData(999, "Unknown")]
    public async Task GetCurrentWeatherAsync_MapsWeatherCodeToCorrectDescription(int code, string expectedDescription)
    {
        var json = BuildWeatherJson(temperature: 10, humidity: 50, weatherCode: code, windSpeed: 5);

        var service = new WeatherService(FakeHttpMessageHandler.CreateClient(json));

        var weather = await service.GetCurrentWeatherAsync(TestLocation);

        Assert.NotNull(weather);
        Assert.Equal(expectedDescription, weather.Conditions);
    }
}
