using Formable.Internal;

namespace Formable;

/// <summary>
/// Official .NET client for the Formable API (v1).
/// </summary>
public sealed class FormableClient : IDisposable
{
    public const string DefaultBaseUrl = FormableHttpClient.DefaultBaseUrl;
    public const string Version = FormableHttpClient.Version;

    private readonly FormableHttpClient _http;

    /// <summary>Create a client with the given API key.</summary>
    public FormableClient(string apiKey)
        : this(new FormableOptions { ApiKey = apiKey })
    {
    }

    /// <summary>Create a client from <see cref="FormableOptions"/>.</summary>
    public FormableClient(FormableOptions options)
    {
        _http = new FormableHttpClient(options);
        Templates = new Templates(_http);
        SignatureRequests = new SignatureRequests(_http);
        RedlineRequests = new RedlineRequests(_http);
    }

    public Templates Templates { get; }

    public SignatureRequests SignatureRequests { get; }

    public RedlineRequests RedlineRequests { get; }

    public Task<BillingResponse> BillingAsync(CancellationToken cancellationToken = default) =>
        _http.GetAsync<BillingResponse>("/billing", cancellationToken);

    public Task<HealthResponse> HealthAsync(CancellationToken cancellationToken = default) =>
        _http.GetAsync<HealthResponse>("/health", cancellationToken);

    public void Dispose() => _http.Dispose();
}
