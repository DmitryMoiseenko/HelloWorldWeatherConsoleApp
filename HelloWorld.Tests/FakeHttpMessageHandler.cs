using System.Net;
using System.Text;

namespace HelloWorld.Tests;

/// <summary>
/// A test double for HttpMessageHandler that returns pre-configured responses
/// without making real network calls.
/// </summary>
public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public FakeHttpMessageHandler(string responseJson, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        _responder = _ => new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
        };
    }

    public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken) =>
        Task.FromResult(_responder(request));

    public static HttpClient CreateClient(string responseJson, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new(new FakeHttpMessageHandler(responseJson, statusCode))
        {
            DefaultRequestHeaders = { { "User-Agent", "Test/1.0" } }
        };

    public static HttpClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
        new(new FakeHttpMessageHandler(responder))
        {
            DefaultRequestHeaders = { { "User-Agent", "Test/1.0" } }
        };
}
