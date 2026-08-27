using System.Text.Json.Serialization;

namespace Formable;

public sealed record SignatureRequestEventsResponse(IReadOnlyList<SignatureRequestEvent> SignatureRequestEvents);

public sealed record SignatureRequestEvent(EventMetadata Event, SigningPayload Signing);

public sealed record RedlineRequestEventsResponse(IReadOnlyList<RedlineRequestEvent> RedlineRequestEvents);

public sealed record RedlineRequestEvent(EventMetadata Event, RedliningPayload Redlining);

public sealed record EventMetadata(
    [property: JsonPropertyName("event_id")] string EventId,
    [property: JsonPropertyName("event_category")] string EventCategory,
    [property: JsonPropertyName("event_type")] string EventType,
    [property: JsonPropertyName("event_time")] long EventTime);

public sealed record SigningPayload(
    [property: JsonPropertyName("signature_request_id")] string SignatureRequestId,
    [property: JsonPropertyName("recipient_signature_id")] string? RecipientSignatureId = null);

public sealed record RedliningPayload(
    [property: JsonPropertyName("redline_request_id")] string RedlineRequestId,
    [property: JsonPropertyName("redline_member_role")] string? RedlineMemberRole = null,
    [property: JsonPropertyName("redline_edit_insertion")] string? RedlineEditInsertion = null,
    [property: JsonPropertyName("redline_edit_deletion")] string? RedlineEditDeletion = null,
    string? Content = null,
    [property: JsonPropertyName("change_type")] string? ChangeType = null,
    [property: JsonPropertyName("comment_added")] string? CommentAdded = null,
    string? Message = null,
    [property: JsonPropertyName("author_email")] string? AuthorEmail = null);
