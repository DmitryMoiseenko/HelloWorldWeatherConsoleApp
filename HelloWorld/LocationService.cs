using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace HelloWorld;

public class LocationService(HttpClient httpClient)
{
    private const string GeocodingApiUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string IpGeolocationApiUrl = "http://ip-api.com/json/?fields=status,lat,lon,city,country";

    /// <summary>
    /// Resolves a location by searching for the given city/place name.
    /// </summary>
    public async Task<Location?> ResolveByNameAsync(string query)
    {
        var url = $"{GeocodingApiUrl}?name={Uri.EscapeDataString(query)}&count=1";
        var response = await httpClient.GetFromJsonAsync<GeocodingApiResponse>(url);
        var result = response?.Results?.FirstOrDefault();

        if (result is null)
        {
            Console.Error.WriteLine($"Could not find location: {query}");
            return null;
        }

        return new Location(result.Name, result.Latitude, result.Longitude);
    }

    /// <summary>
    /// Resolves the approximate location of the current machine based on its public IP address.
    /// </summary>
    public async Task<Location?> ResolveByIpAsync()
    {
        var response = await httpClient.GetFromJsonAsync<IpGeolocationApiResponse>(IpGeolocationApiUrl);

        if (response?.Status != "success")
        {
            return null;
        }

        var name = $"{response.City}, {response.Country}";
        Console.WriteLine($"Detected location: {name}");

        return new Location(name, response.Latitude, response.Longitude);
    }
}

file record GeocodingApiResponse(List<GeocodingResult>? Results);
file record GeocodingResult(string Name, double Latitude, double Longitude);

file record IpGeolocationApiResponse(
    string Status,
    [property: JsonPropertyName("lat")] double Latitude,
    [property: JsonPropertyName("lon")] double Longitude,
    string City,
    string Country);
