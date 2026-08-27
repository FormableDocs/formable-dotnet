using System.Net.Http.Headers;
using System.Text;

namespace Formable.Internal;

internal sealed class FormableHttpClient : IDisposable
{
    internal const string DefaultBaseUrl = "https://api.formabledocs.com/v1";
    internal const string Version = "0.1.0";

    private static readonly Dictionary<string, string> EmptyQuery = [];

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _http;
    private readonly TimeSpan _timeout;
    private readonly bool _ownsHttpClient;

    internal FormableHttpClient(FormableOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new ArgumentException("Formable API key is required", nameof(options));
        }

        _apiKey = options.ApiKey;
        var resolved = string.IsNullOrWhiteSpace(options.BaseUrl) ? DefaultBaseUrl : options.BaseUrl;
        _baseUrl = resolved.TrimEnd('/');
        _timeout = options.Timeout <= TimeSpan.Zero ? TimeSpan.FromSeconds(60) : options.Timeout;
        if (options.HttpClient == null)
        {
            _http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
            _ownsHttpClient = true;
        }
        else
        {
            _http = options.HttpClient;
            _ownsHttpClient = false;
        }
    }

    internal Task<T> GetAsync<T>(string path, CancellationToken cancellationToken = default) =>
        GetAsync<T>(path, EmptyQuery, cancellationToken);

    internal Task<T> GetAsync<T>(
        string path,
        IReadOnlyDictionary<string, string> query,
        CancellationToken cancellationToken = default) =>
        SendAsync<T>(HttpMethod.Get, path, query, jsonBody: null, form: null, cancellationToken);

    internal Task<T> PostAsync<T>(string path, CancellationToken cancellationToken = default) =>
        PostAsync<T>(path, body: null, cancellationToken);

    internal Task<T> PostAsync<T>(string path, object? body, CancellationToken cancellationToken = default) =>
        SendAsync<T>(HttpMethod.Post, path, EmptyQuery, body, form: null, cancellationToken);

    internal Task<T> PutAsync<T>(string path, object body, CancellationToken cancellationToken = default) =>
        SendAsync<T>(HttpMethod.Put, path, EmptyQuery, body, form: null, cancellationToken);

    internal Task<T> PostFormAsync<T>(
        string path,
        MultipartFormDataContent form,
        CancellationToken cancellationToken = default) =>
        SendAsync<T>(HttpMethod.Post, path, EmptyQuery, jsonBody: null, form, cancellationToken);

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string path,
        IReadOnlyDictionary<string, string> query,
        object? jsonBody,
        MultipartFormDataContent? form,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, BuildUri(path, query));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", $"formable-dotnet/{Version}");

        if (form != null)
        {
            request.Content = form;
        }
        else if (jsonBody != null)
        {
            request.Content = new StringContent(Json.Serialize(jsonBody), Encoding.UTF8, "application/json");
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(_timeout);

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"The Formable API request timed out after {_timeout.TotalSeconds} seconds.");
        }

        using (response)
        {
            var text = await response.Content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            if (!response.IsSuccessStatusCode)
            {
                var parsed = Json.Parse(text);
                throw new FormableException(ErrorMessage(parsed, status), status, parsed);
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return default!;
            }

            return Json.Deserialize<T>(text);
        }
    }

    private Uri BuildUri(string path, IReadOnlyDictionary<string, string> query)
    {
        var url = new StringBuilder(_baseUrl).Append(path);
        var first = true;
        foreach (var (key, value) in query)
        {
            url.Append(first ? '?' : '&');
            first = false;
            url.Append(Uri.EscapeDataString(key)).Append('=').Append(Uri.EscapeDataString(value));
        }

        return new Uri(url.ToString(), UriKind.Absolute);
    }

    private static string ErrorMessage(object? parsed, int status)
    {
        if (parsed is Dictionary<string, object?> map
            && map.TryGetValue("error", out var error)
            && error is string message
            && !string.IsNullOrWhiteSpace(message))
        {
            return message;
        }

        return $"Request failed with status {status}";
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _http.Dispose();
        }
    }
}
