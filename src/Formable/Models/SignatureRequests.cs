namespace Formable;

public sealed record Party(string Email, string Name);

public sealed record Signer(string Email, string Name, string? Role = null);

public sealed record FieldValue(string FieldId, string Value);

public sealed record CreateSignatureRequest(
    string TemplateId,
    IReadOnlyList<Signer> Signers,
    Party? Sender = null,
    bool? TestMode = null,
    IReadOnlyList<FieldValue>? Fields = null);

public enum SignatureRequestStatus
{
    Created,
    Completed,
    Expired,
    Unknown,
}

public sealed record SignatureRequestSigner(string Email, string Name, string RecipientSignatureId);

public enum SignatureRequestFieldType
{
    Text,
    Paragraph,
    Checkbox,
    Date,
    Amount,
    Dropdown,
    Signature,
    Unknown,
}

public sealed record SignatureRequestField(
    string FieldId,
    SignatureRequestFieldType Type,
    bool Required,
    bool Filled,
    string? RecipientSignatureId,
    object? Value,
    string? Label,
    string? Role,
    string? Unit,
    string? SignedAt);

public sealed record SignatureRequest(
    string SignatureRequestId,
    string TemplateId,
    IReadOnlyList<SignatureRequestSigner> Signers,
    Party Sender,
    SignatureRequestStatus Status,
    bool TestMode,
    IReadOnlyList<SignatureRequestField>? Fields);

public sealed record SignatureRequestListItem(
    string SignatureRequestId,
    string TemplateId,
    Party Signer,
    Party Sender,
    SignatureRequestStatus Status,
    bool TestMode);

public sealed record SigningUrlResponse(string SigningUrl, string ExpiresAt);

public sealed record SignedEnvelopeResponse(string SignedEnvelopePresignedUrl);
