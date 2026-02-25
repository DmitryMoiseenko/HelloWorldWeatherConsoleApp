# HelloWorld Architecture

## Exporting to Images

To generate PNG or SVG images from these diagrams:

1. **Online (no install):** Go to [mermaid.live](https://mermaid.live), paste the content from any `.mmd` file in the `diagrams/` folder, then use **Actions → PNG** or **Actions → SVG** to download.

2. **With Node.js:** Install Mermaid CLI and run:
   ```bash
   npm install -g @mermaid-js/mermaid-cli
   mmdc -i diagrams/component.mmd -o architecture.png
   ```

3. **VS Code:** Install the "Mermaid Preview" or "Mermaid Editor" extension; some support export to image.

## System Context

```mermaid
flowchart TB
    subgraph User["👤 User"]
        CLI[Console / CLI]
    end

    subgraph HelloWorld["HelloWorld App"]
        direction TB
        App[Console Application]
    end

    subgraph External["External APIs"]
        Geocoding[Open-Meteo Geocoding<br/>geocoding-api.open-meteo.com]
        IPGeo[IP-API.com<br/>ip-api.com]
        Weather[Open-Meteo Weather<br/>api.open-meteo.com]
    end

    CLI -->|"args (city name)"| App
    CLI -->|"no args"| App
    App -->|"search by name"| Geocoding
    App -->|"resolve by IP"| IPGeo
    App -->|"forecast by coordinates"| Weather
    App -->|"weather output"| CLI
```

## Component Diagram

```mermaid
flowchart TB
    subgraph HelloWorld["HelloWorld Project"]
        subgraph Host["Host Layer"]
            Program["Program.cs<br/>Entry point & orchestration"]
        end

        subgraph Services["Service Layer"]
            LocationService["LocationService<br/>Geocoding & IP lookup"]
            WeatherService["WeatherService<br/>Weather forecast"]
        end

        subgraph Domain["Domain"]
            Models["Models<br/>Location, WeatherData"]
        end
    end

    subgraph External["External APIs"]
        Geocoding[Open-Meteo Geocoding]
        IPGeo[IP-API.com]
        Weather[Open-Meteo Weather]
    end

    Program -->|"ResolveByNameAsync<br/>ResolveByIpAsync"| LocationService
    Program -->|"GetCurrentWeatherAsync"| WeatherService
    LocationService --> Models
    WeatherService --> Models
    LocationService -->|"GET /v1/search"| Geocoding
    LocationService -->|"GET /json"| IPGeo
    WeatherService -->|"GET /v1/forecast"| Weather
```

## Data Flow (Sequence)

```mermaid
sequenceDiagram
    participant User
    participant Program
    participant LocationService
    participant WeatherService
    participant Geocoding as Open-Meteo Geocoding
    participant IPAPI as IP-API.com
    participant Weather as Open-Meteo Weather

    alt User provides city name
        User->>Program: dotnet run London
        Program->>LocationService: ResolveByNameAsync("London")
        LocationService->>Geocoding: GET /v1/search?name=London
        Geocoding-->>LocationService: { results: [{ name, lat, lon }] }
        LocationService-->>Program: Location
    else User provides no args
        User->>Program: dotnet run
        Program->>LocationService: ResolveByIpAsync()
        LocationService->>IPAPI: GET /json/?fields=...
        IPAPI-->>LocationService: { status, lat, lon, city, country }
        LocationService-->>Program: Location
    end

    Program->>WeatherService: GetCurrentWeatherAsync(location)
    WeatherService->>Weather: GET /v1/forecast?latitude=&longitude=...
    Weather-->>WeatherService: { current: { temp, humidity, ... } }
    WeatherService-->>Program: WeatherData
    Program->>User: Print weather to console
```

## Project Structure

```mermaid
flowchart LR
    subgraph Solution["HelloWorld.slnx"]
        subgraph Main["HelloWorld"]
            P[Program.cs]
            LS[LocationService.cs]
            WS[WeatherService.cs]
            M[Models.cs]
        end

        subgraph Tests["HelloWorld.Tests"]
            LST[LocationServiceTests]
            WST[WeatherServiceTests]
            FH[FakeHttpMessageHandler]
        end
    end

    Tests -.->|"references"| Main
```

## Dependencies

| Component       | Depends On                          |
|----------------|-------------------------------------|
| Program        | LocationService, WeatherService      |
| LocationService| HttpClient, Models (Location)        |
| WeatherService | HttpClient, Models (Location, WeatherData) |
| HelloWorld.Tests | HelloWorld, xUnit, FakeHttpMessageHandler |
