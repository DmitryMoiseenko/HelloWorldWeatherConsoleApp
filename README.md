# HelloWorld Weather Console App

A .NET console application that fetches and displays current weather conditions for any location.

## Features

- **Auto-detect location** from your public IP address (no arguments needed)
- **Search by city name** — pass any city as a command-line argument
- Displays temperature, humidity, wind speed, and conditions
- No API keys required — uses free public APIs

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Quick Start

```bash
# Clone the repository
git clone https://github.com/DmitryMoiseenko/HelloWorldWeatherConsoleApp.git
cd HelloWorldWeatherConsoleApp

# Run with auto-detected location
dotnet run --project HelloWorld

# Run with a specific city
dotnet run --project HelloWorld -- London
dotnet run --project HelloWorld -- "New York"
```

### Example Output

```
Weather for London
  Conditions:  Partly cloudy
  Temperature: 13.7°C
  Humidity:    70%
  Wind:        8.9 km/h
```

## Project Structure

```
HelloWorldWeatherConsoleApp/
├── HelloWorld.slnx                # Solution file
├── HelloWorld/                    # Main application
│   ├── Program.cs                 # Entry point & orchestration
│   ├── LocationService.cs         # Geocoding & IP-based location
│   ├── WeatherService.cs          # Weather data fetching
│   └── Models.cs                  # Location & WeatherData records
├── HelloWorld.Tests/              # Unit tests (xUnit)
│   ├── LocationServiceTests.cs
│   ├── WeatherServiceTests.cs
│   └── FakeHttpMessageHandler.cs
└── diagrams/                      # Architecture diagrams (Mermaid)
```

## APIs Used

| API | Purpose | Documentation |
|-----|---------|---------------|
| [Open-Meteo Geocoding](https://open-meteo.com/en/docs/geocoding-api) | City name to coordinates | Free, no key required |
| [Open-Meteo Weather](https://open-meteo.com/en/docs) | Current weather forecast | Free, no key required |
| [IP-API](https://ip-api.com/) | IP-based geolocation | Free for non-commercial use |

## Running Tests

```bash
dotnet test
```

## Architecture

See [ARCHITECTURE.md](ARCHITECTURE.md) for detailed diagrams (system context, components, data flow).
Printable version available at `diagrams/architecture.html`.

## License

This project is provided as-is for learning purposes.
