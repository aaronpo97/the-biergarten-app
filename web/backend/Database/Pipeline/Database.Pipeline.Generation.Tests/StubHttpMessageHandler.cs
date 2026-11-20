using System.Net;

namespace Biergarten.Pipeline.Tests;

public sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
    : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    public IReadOnlyList<string> RequestedUrls =>
        [.. Requests.Select(request => request.RequestUri?.AbsoluteUri ?? string.Empty)];

    public static StubHttpMessageHandler ReturningJson(
        string json,
        HttpStatusCode status = HttpStatusCode.OK
    ) =>
        new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
        });

    public static StubHttpMessageHandler ReturningSequence(params string[] bodies)
    {
        int index = 0;

        return new StubHttpMessageHandler(_ =>
        {
            string body = bodies[Math.Min(index, bodies.Length - 1)];
            index++;

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json"),
            };
        });
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        Requests.Add(request);
        return Task.FromResult(respond(request));
    }

    public IHttpClientFactory AsFactory()
    {
        HttpClient client = new(this);
        client.DefaultRequestHeaders.Add(
            "User-Agent",
            global::Biergarten.Pipeline.Infrastructure.Enrichment.HttpClientNames.UserAgent
        );

        return new SingleClientFactory(client);
    }

    private sealed class SingleClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }
}
