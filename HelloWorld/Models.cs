namespace HelloWorld;

/// <summary>
/// Represents a geographic location with a display name and coordinates.
/// </summary>
public record Location(string Name, double Latitude, double Longitude);

/// <summary>
/// Represents current weather conditions at a location.
/// </summary>
public record WeatherData(
    double TemperatureCelsius,
    int    HumidityPercent,
    double WindSpeedKmh,
    string Conditions);
