namespace Formable;

/// <summary>
/// Configuration for <see cref="FormableClient"/>.
/// </summary>
public sealed class FormableOptions
{
    /// <summary>Your Formable API key (sent as a bearer token). Required.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Override the API base URL. Defaults to <c>https://api.formabledocs.com/v1</c>.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Per-request timeout. Defaults to 60 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Optional <see cref="HttpClient"/>. When set, the SDK does not dispose it.
    /// Use this to share a client from <c>IHttpClientFactory</c>.
    /// </summary>
    public HttpClient? HttpClient { get; set; }
}
