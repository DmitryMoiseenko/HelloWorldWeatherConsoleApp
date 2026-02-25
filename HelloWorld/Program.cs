using HelloWorld;

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("User-Agent", "HelloWorld/1.0");

var locationService = new LocationService(httpClient);
var weatherService = new WeatherService(httpClient);

var location = args.Length > 0
    ? await locationService.ResolveByNameAsync(string.Join(" ", args))
    : await locationService.ResolveByIpAsync();

if (location is null)
{
    Console.Error.WriteLine("Could not determine location. Try passing a city name: dotnet run London");
    return 1;
}

var weather = await weatherService.GetCurrentWeatherAsync(location);

if (weather is null)
{
    Console.Error.WriteLine("Could not fetch weather data.");
    return 1;
}

PrintWeather(location.Name, weather);
return 0;

static void PrintWeather(string locationName, WeatherData weather)
{
    Console.WriteLine();
    Console.WriteLine($"Weather for {locationName}");
    Console.WriteLine($"  Conditions:  {weather.Conditions}");
    Console.WriteLine($"  Temperature: {weather.TemperatureCelsius:F1}°C");
    Console.WriteLine($"  Humidity:    {weather.HumidityPercent}%");
    Console.WriteLine($"  Wind:        {weather.WindSpeedKmh:F1} km/h");
}
