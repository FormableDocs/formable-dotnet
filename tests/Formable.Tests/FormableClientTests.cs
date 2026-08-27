using System.Text.Json.Nodes;

namespace Formable.Tests;

public class FormableClientTests
{
    [Fact]
    public void RequiresApiKey()
    {
        Assert.Throws<ArgumentException>(() => new FormableClient(""));
        Assert.Throws<ArgumentException>(() => new FormableClient(new FormableOptions { ApiKey = "  " }));
    }

    [Fact]
    public async Task SendsBearerTokenAndBaseUrl()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { status = "healthy" });
        using var client = api.Client();

        var health = await client.HealthAsync();

        Assert.Equal("healthy", health.Status);
        Assert.Equal("Bearer test-key", api.Last.Authorization);
        Assert.Equal("/v1/health", api.Last.Path);
    }

    [Fact]
    public async Task ErrorRaisesFormableException()
    {
        var api = new RecordingHandler();
        api.Enqueue(404, new { error = "Template not found for id abc" });
        using var client = api.Client();

        var error = await Assert.ThrowsAsync<FormableException>(
            () => client.SignatureRequests.GetAsync("abc"));

        Assert.Equal(404, error.Status);
        Assert.Equal("Template not found for id abc", error.Message);
        Assert.Equal(
            new Dictionary<string, object?> { ["error"] = "Template not found for id abc" },
            error.Body);
    }

    [Fact]
    public async Task CreateTemplateMultipart()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { templateId = "tmpl_1" });
        using var client = api.Client();

        var result = await client.Templates.CreateAsync(
            "file-bytes"u8.ToArray(),
            "nda.docx",
            [new TemplateSignerRole("Client", 0)]);

        Assert.Equal("tmpl_1", result.TemplateId);
        Assert.Equal("/v1/templates", api.Last.Path);
        Assert.StartsWith("multipart/form-data", api.Last.ContentType, StringComparison.Ordinal);
        Assert.True(
            api.LastBody.Contains("name=\"filename\"", StringComparison.Ordinal)
            || api.LastBody.Contains("name=filename", StringComparison.Ordinal));
        Assert.Contains("nda.docx", api.LastBody, StringComparison.Ordinal);
        Assert.Contains("""[{"name":"Client","order":0}]""", api.LastBody, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CreateSignatureRequestBody()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { signatureRequestId = "sr_1" });
        using var client = api.Client();

        await client.SignatureRequests.CreateAsync(
            new CreateSignatureRequest(
                "tmpl_1",
                [new Signer("jane@example.com", "Jane", "Client")],
                TestMode: true,
                Fields: [new FieldValue("field_1", "hello")]));

        AssertJson(
            """
            {
              "templateId": "tmpl_1",
              "signers": [{"email": "jane@example.com", "name": "Jane", "role": "Client"}],
              "testMode": true,
              "fields": [{"fieldId": "field_1", "value": "hello"}]
            }
            """,
            api.LastBody);
    }

    [Fact]
    public async Task CreateEmbeddedSignatureRequest()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { signatureRequestId = "sr_1" });
        using var client = api.Client();

        await client.SignatureRequests.CreateEmbeddedAsync(
            new CreateSignatureRequest("tmpl_1", [new Signer("jane@example.com", "Jane")]));

        Assert.Equal("/v1/signature-requests/embedded", api.Last.Path);
        AssertJson(
            """
            {
              "templateId": "tmpl_1",
              "signers": [{"email": "jane@example.com", "name": "Jane"}]
            }
            """,
            api.LastBody);
    }

    [Fact]
    public async Task ListWithUpdatedSinceInstant()
    {
        var api = new RecordingHandler();
        api.Enqueue(Array.Empty<object>());
        using var client = api.Client();

        await client.SignatureRequests.ListAsync(DateTimeOffset.Parse("2026-01-01T00:00:00Z"));

        Assert.Equal("updatedSince=2026-01-01T00:00:00Z", api.Last.Query);
    }

    [Fact]
    public async Task ListWithoutUpdatedSinceOmitsParam()
    {
        var api = new RecordingHandler();
        api.Enqueue(Array.Empty<object>());
        using var client = api.Client();

        await client.RedlineRequests.ListAsync();

        Assert.Equal("", api.Last.Query);
    }

    [Fact]
    public async Task CreateRedlineRequestBody()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { redlineRequestId = "rr_1", templateId = "tmpl_2" });
        using var client = api.Client();

        await client.RedlineRequests.CreateAsync(
            new CreateRedlineRequest(
                "tmpl_1",
                [new RedlineMember("a@example.com", "A", RedlineMemberRole.DisclosingParty)],
                Metadata: new RedlineRequestMetadata("Mutual NDA")));

        AssertJson(
            """
            {
              "templateId": "tmpl_1",
              "members": [{"email": "a@example.com", "displayName": "A", "role": "DisclosingParty"}],
              "metadata": {"subject": "Mutual NDA"}
            }
            """,
            api.LastBody);
    }

    [Fact]
    public async Task PathParamsAreEncoded()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { members = Array.Empty<object>() });
        using var client = api.Client();

        await client.RedlineRequests.UpdateMembersAsync(
            "id/with slash",
            [new RedlineMember("a@b.com", "A", RedlineMemberRole.ReceivingParty)]);

        Assert.Equal("/v1/redline-requests/id%2Fwith%20slash/members", api.Last.Path);
        Assert.Equal("PUT", api.Last.Method);
    }

    [Fact]
    public async Task CreateSigningUrlPath()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { signingUrl = "https://example.com", expiresAt = "soon" });
        using var client = api.Client();

        await client.SignatureRequests.CreateSigningUrlAsync("rsig_1");

        Assert.Equal("/v1/recipient-signatures/rsig_1/url", api.Last.Path);
        Assert.Equal("POST", api.Last.Method);
    }

    [Fact]
    public async Task CreateRedlineUrlBody()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { redlineUrl = "https://example.com", expiresAt = "soon" });
        using var client = api.Client();

        await client.RedlineRequests.CreateUrlAsync("rr_1", "member@example.com");

        Assert.Equal("/v1/redline-requests/rr_1/url", api.Last.Path);
        AssertJson("""{"memberEmail":"member@example.com"}""", api.LastBody);
    }

    [Fact]
    public async Task GetSignedEnvelopePath()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { signedEnvelopePresignedUrl = "https://s3.example.com" });
        using var client = api.Client();

        await client.SignatureRequests.GetSignedEnvelopeAsync("sr_1");

        Assert.Equal("/v1/signature-requests/sr_1/signed-envelope", api.Last.Path);
    }

    [Fact]
    public async Task GetEventsPaths()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { signatureRequestEvents = Array.Empty<object>() });
        api.EnqueueJson("""{"redlineRequestEvents":[]}""");
        using var client = api.Client();

        await client.SignatureRequests.GetEventsAsync("sr_1");
        await client.RedlineRequests.GetEventsAsync("rr_1");

        Assert.Equal("/v1/signature-requests/sr_1/events", api[0].Path);
        Assert.Equal("/v1/redline-requests/rr_1/events", api[1].Path);
    }

    [Fact]
    public async Task Billing()
    {
        var api = new RecordingHandler();
        api.Enqueue(new { numberOfRedliningSessions = 42 });
        using var client = api.Client();

        Assert.Equal(42, (await client.BillingAsync()).NumberOfRedliningSessions);
    }

    [Fact]
    public async Task CreateEditUrlPath()
    {
        var api = new RecordingHandler();
        api.Enqueue(
            new
            {
                editUrl = "https://app.formabledocs.com/template-setup/tmpl_1",
                expiresAt = "2026-01-16T10:30:00.000Z",
            });
        using var client = api.Client();

        await client.Templates.CreateEditUrlAsync("tmpl_1");

        Assert.Equal("/v1/templates/tmpl_1/edit-url", api.Last.Path);
        Assert.Equal("POST", api.Last.Method);
    }

    private static void AssertJson(string expected, string actual) =>
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)));
}
