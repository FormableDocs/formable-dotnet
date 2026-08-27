using System.Globalization;

namespace Formable.Internal;

internal static class Paths
{
    internal static string Encode(string value) => Uri.EscapeDataString(value);

    internal static Dictionary<string, string> UpdatedSince(string? updatedSince)
    {
        if (updatedSince == null)
        {
            return [];
        }

        return new Dictionary<string, string> { ["updatedSince"] = updatedSince };
    }

    internal static string FormatUpdatedSince(DateTimeOffset updatedSince) =>
        updatedSince.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    internal static string Templates() => "/templates";

    internal static string TemplateEditUrl(string templateId) =>
        $"/templates/{Encode(templateId)}/edit-url";

    internal static string SignatureRequests() => "/signature-requests";

    internal static string SignatureRequest(string signatureRequestId) =>
        $"/signature-requests/{Encode(signatureRequestId)}";

    internal static string SignatureRequestEvents(string signatureRequestId) =>
        $"{SignatureRequest(signatureRequestId)}/events";

    internal static string SignedEnvelope(string signatureRequestId) =>
        $"{SignatureRequest(signatureRequestId)}/signed-envelope";

    internal static string EmbeddedSignatureRequests() => "/signature-requests/embedded";

    internal static string SigningUrl(string recipientSignatureId) =>
        $"/recipient-signatures/{Encode(recipientSignatureId)}/url";

    internal static string RedlineRequests() => "/redline-requests";

    internal static string RedlineRequest(string redlineRequestId) =>
        $"/redline-requests/{Encode(redlineRequestId)}";

    internal static string RedlineMembers(string redlineRequestId) =>
        $"{RedlineRequest(redlineRequestId)}/members";

    internal static string RedlineUrl(string redlineRequestId) =>
        $"{RedlineRequest(redlineRequestId)}/url";

    internal static string RedlineEvents(string redlineRequestId) =>
        $"{RedlineRequest(redlineRequestId)}/events";
}
