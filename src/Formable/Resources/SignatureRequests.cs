using Formable.Internal;

namespace Formable;

public sealed class SignatureRequests
{
    private readonly FormableHttpClient _http;

    internal SignatureRequests(FormableHttpClient http)
    {
        _http = http;
    }

    public Task<SignatureRequest> CreateAsync(
        CreateSignatureRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TemplateId);
        ArgumentNullException.ThrowIfNull(request.Signers);
        return _http.PostAsync<SignatureRequest>(Paths.SignatureRequests(), request, cancellationToken);
    }

    public Task<SignatureRequest> CreateEmbeddedAsync(
        CreateSignatureRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TemplateId);
        ArgumentNullException.ThrowIfNull(request.Signers);
        return _http.PostAsync<SignatureRequest>(Paths.EmbeddedSignatureRequests(), request, cancellationToken);
    }

    public Task<IReadOnlyList<SignatureRequestListItem>> ListAsync(
        CancellationToken cancellationToken = default) =>
        ListCoreAsync(updatedSince: null, cancellationToken);

    public Task<IReadOnlyList<SignatureRequestListItem>> ListAsync(
        DateTimeOffset updatedSince,
        CancellationToken cancellationToken = default) =>
        ListCoreAsync(Paths.FormatUpdatedSince(updatedSince), cancellationToken);

    public Task<IReadOnlyList<SignatureRequestListItem>> ListAsync(
        string updatedSince,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(updatedSince);
        return ListCoreAsync(updatedSince, cancellationToken);
    }

    private async Task<IReadOnlyList<SignatureRequestListItem>> ListCoreAsync(
        string? updatedSince,
        CancellationToken cancellationToken)
    {
        var items = await _http
            .GetAsync<List<SignatureRequestListItem>>(
                Paths.SignatureRequests(),
                Paths.UpdatedSince(updatedSince),
                cancellationToken)
            .ConfigureAwait(false);
        return items;
    }

    public Task<SignatureRequest> GetAsync(
        string signatureRequestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signatureRequestId);
        return _http.GetAsync<SignatureRequest>(Paths.SignatureRequest(signatureRequestId), cancellationToken);
    }

    public Task<SignatureRequestEventsResponse> GetEventsAsync(
        string signatureRequestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signatureRequestId);
        return _http.GetAsync<SignatureRequestEventsResponse>(
            Paths.SignatureRequestEvents(signatureRequestId),
            cancellationToken);
    }

    public Task<SignedEnvelopeResponse> GetSignedEnvelopeAsync(
        string signatureRequestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signatureRequestId);
        return _http.GetAsync<SignedEnvelopeResponse>(
            Paths.SignedEnvelope(signatureRequestId),
            cancellationToken);
    }

    public Task<SigningUrlResponse> CreateSigningUrlAsync(
        string recipientSignatureId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientSignatureId);
        return _http.PostAsync<SigningUrlResponse>(Paths.SigningUrl(recipientSignatureId), cancellationToken);
    }
}
