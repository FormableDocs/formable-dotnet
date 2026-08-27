namespace Formable;

public enum RedlineMemberRole
{
    DisclosingParty,
    ReceivingParty,
    DisclosingCounsel,
    ReceivingCounsel,
    Unknown,
}

public enum RedlineRequestStatus
{
    DisclosingPartyDraft,
    DisclosingPartyRequestedReview,
    DocumentReadyForSigning,
    ReceivingPartyDraft,
    ReceivingPartyOpened,
    ReceivingPartyRequestedReview,
    Unknown,
}

public enum RedlineRoundParty
{
    Disclosing,
    Receiving,
    Unknown,
}

public sealed record RedlineMember(string Email, string DisplayName, RedlineMemberRole Role);

public sealed record RedlineRequestMetadata(string? Subject = null);

public sealed record CreateRedlineRequest(
    string TemplateId,
    IReadOnlyList<RedlineMember> Members,
    bool? TestMode = null,
    RedlineRequestMetadata? Metadata = null);

public sealed record CreateRedlineRequestResponse(string RedlineRequestId, string TemplateId);

public sealed record RedlineRequest(
    string TemplateId,
    RedlineRequestStatus Status,
    IReadOnlyList<RedlineMember> Members,
    bool TestMode,
    RedlineRoundParty CurrentRound);

public sealed record RedlineMembersResponse(IReadOnlyList<RedlineMember> Members);

public sealed record RedlineUrlResponse(string RedlineUrl, string ExpiresAt);
