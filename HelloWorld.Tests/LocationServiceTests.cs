namespace HelloWorld.Tests;

public class LocationServiceTests
{
    // -------------------------------------------------------------------------
    // ResolveByNameAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task ResolveByNameAsync_ReturnsLocation_WhenCityIsFound()
    {
        var json = """
            {
              "results": [
                { "name": "London", "latitude": 51.5, "longitude": -0.12 }
              ]
            }
            """;

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByNameAsync("London");

        Assert.NotNull(location);
        Assert.Equal("London", location.Name);
        Assert.Equal(51.5, location.Latitude);
        Assert.Equal(-0.12, location.Longitude);
    }

    [Fact]
    public async Task ResolveByNameAsync_ReturnsNull_WhenResultsAreEmpty()
    {
        var json = """{ "results": [] }""";

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByNameAsync("UnknownPlace");

        Assert.Null(location);
    }

    [Fact]
    public async Task ResolveByNameAsync_ReturnsNull_WhenResultsAreMissing()
    {
        var json = """{}""";

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByNameAsync("UnknownPlace");

        Assert.Null(location);
    }

    [Fact]
    public async Task ResolveByNameAsync_EscapesSpecialCharactersInQuery()
    {
        var json = """
            {
              "results": [
                { "name": "New York", "latitude": 40.71, "longitude": -74.0 }
              ]
            }
            """;

        HttpRequestMessage? capturedRequest = null;
        var client = FakeHttpMessageHandler.CreateClient(request =>
        {
            capturedRequest = request;
            return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };
        });

        var service = new LocationService(client);
        await service.ResolveByNameAsync("New York");

        Assert.NotNull(capturedRequest);
        Assert.Contains("New%20York", capturedRequest.RequestUri!.Query);
    }

    // -------------------------------------------------------------------------
    // ResolveByIpAsync
    // -------------------------------------------------------------------------

    [Fact]
    public async Task ResolveByIpAsync_ReturnsLocation_WhenStatusIsSuccess()
    {
        var json = """
            {
              "status": "success",
              "lat": 51.5,
              "lon": -0.12,
              "city": "London",
              "country": "United Kingdom"
            }
            """;

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByIpAsync();

        Assert.NotNull(location);
        Assert.Equal("London, United Kingdom", location.Name);
        Assert.Equal(51.5, location.Latitude);
        Assert.Equal(-0.12, location.Longitude);
    }

    [Fact]
    public async Task ResolveByIpAsync_ReturnsNull_WhenStatusIsFail()
    {
        var json = """{ "status": "fail", "message": "private range" }""";

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByIpAsync();

        Assert.Null(location);
    }

    [Fact]
    public async Task ResolveByIpAsync_ReturnsNull_WhenResponseBodyIsEmpty()
    {
        var json = """{}""";

        var service = new LocationService(FakeHttpMessageHandler.CreateClient(json));

        var location = await service.ResolveByIpAsync();

        Assert.Null(location);
    }
}
