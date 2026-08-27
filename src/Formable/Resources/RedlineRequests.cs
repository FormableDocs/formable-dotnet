using Formable.Internal;

namespace Formable;

public sealed class RedlineRequests
{
    private readonly FormableHttpClient _http;

    internal RedlineRequests(FormableHttpClient http)
    {
        _http = http;
    }

    public Task<CreateRedlineRequestResponse> CreateAsync(
        CreateRedlineRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TemplateId);
        ArgumentNullException.ThrowIfNull(request.Members);
        return _http.PostAsync<CreateRedlineRequestResponse>(
            Paths.RedlineRequests(),
            request,
            cancellationToken);
    }

    public Task<IReadOnlyList<RedlineRequest>> ListAsync(
        CancellationToken cancellationToken = default) =>
        ListCoreAsync(updatedSince: null, cancellationToken);

    public Task<IReadOnlyList<RedlineRequest>> ListAsync(
        DateTimeOffset updatedSince,
        CancellationToken cancellationToken = default) =>
        ListCoreAsync(Paths.FormatUpdatedSince(updatedSince), cancellationToken);

    public Task<IReadOnlyList<RedlineRequest>> ListAsync(
        string updatedSince,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(updatedSince);
        return ListCoreAsync(updatedSince, cancellationToken);
    }

    private async Task<IReadOnlyList<RedlineRequest>> ListCoreAsync(
        string? updatedSince,
        CancellationToken cancellationToken)
    {
        var items = await _http
            .GetAsync<List<RedlineRequest>>(
                Paths.RedlineRequests(),
                Paths.UpdatedSince(updatedSince),
                cancellationToken)
            .ConfigureAwait(false);
        return items;
    }

    public Task<RedlineRequest> GetAsync(
        string redlineRequestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redlineRequestId);
        return _http.GetAsync<RedlineRequest>(Paths.RedlineRequest(redlineRequestId), cancellationToken);
    }

    public Task<RedlineMembersResponse> UpdateMembersAsync(
        string redlineRequestId,
        IEnumerable<RedlineMember> members,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redlineRequestId);
        ArgumentNullException.ThrowIfNull(members);
        return _http.PutAsync<RedlineMembersResponse>(
            Paths.RedlineMembers(redlineRequestId),
            new { members = members.ToList() },
            cancellationToken);
    }

    public Task<RedlineUrlResponse> CreateUrlAsync(
        string redlineRequestId,
        string memberEmail,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redlineRequestId);
        ArgumentException.ThrowIfNullOrWhiteSpace(memberEmail);
        return _http.PostAsync<RedlineUrlResponse>(
            Paths.RedlineUrl(redlineRequestId),
            new { memberEmail },
            cancellationToken);
    }

    public Task<RedlineRequestEventsResponse> GetEventsAsync(
        string redlineRequestId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redlineRequestId);
        return _http.GetAsync<RedlineRequestEventsResponse>(
            Paths.RedlineEvents(redlineRequestId),
            cancellationToken);
    }
}
