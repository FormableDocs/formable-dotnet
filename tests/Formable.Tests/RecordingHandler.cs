using System.Net;
using System.Text;

namespace Formable.Tests;

internal sealed class RecordingHandler : HttpMessageHandler
{
    internal sealed record Captured(
        string Method,
        string Path,
        string Query,
        string Authorization,
        string ContentType,
        byte[] Body);

    private readonly List<Captured> _captured = [];
    private readonly Queue<(int Status, string Json)> _responses = [];

    internal void Enqueue(object body) => Enqueue(200, body);

    internal void Enqueue(int status, object body) =>
        _responses.Enqueue((status, body is string json ? json : System.Text.Json.JsonSerializer.Serialize(body)));

    internal void EnqueueJson(string json) => _responses.Enqueue((200, json));

    internal FormableClient Client()
    {
        var http = new HttpClient(this);
        return new FormableClient(
            new FormableOptions
            {
                ApiKey = "test-key",
                BaseUrl = "http://formable.test/v1",
                HttpClient = http,
            });
    }

    internal Captured Last => _captured[^1];

    internal Captured this[int index] => _captured[index];

    internal string LastBody => Encoding.UTF8.GetString(Last.Body);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = request.Content == null
            ? []
            : await request.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        var uri = request.RequestUri ?? throw new InvalidOperationException("Request URI is required");
        _captured.Add(
            new Captured(
                request.Method.Method,
                uri.AbsolutePath,
                string.IsNullOrEmpty(uri.Query) ? "" : Uri.UnescapeDataString(uri.Query.TrimStart('?')),
                request.Headers.Authorization?.ToString() ?? "",
                request.Content?.Headers.ContentType?.ToString() ?? "",
                body));

        var (status, json) = _responses.Count > 0
            ? _responses.Dequeue()
            : (500, """{"error":"no mock response queued"}""");

        return new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
            RequestMessage = request,
        };
    }
}
