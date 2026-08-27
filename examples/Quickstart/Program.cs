using Formable;

var apiKey = Environment.GetEnvironmentVariable("FORMABLE_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Set FORMABLE_API_KEY (from https://app.formabledocs.com/settings).");
    return 1;
}

var baseUrl = Environment.GetEnvironmentVariable("FORMABLE_BASE_URL");
using var formable = string.IsNullOrWhiteSpace(baseUrl)
    ? new FormableClient(apiKey)
    : new FormableClient(new FormableOptions { ApiKey = apiKey, BaseUrl = baseUrl });

try
{
    Dump("health", await formable.HealthAsync());
    Dump("billing", await formable.BillingAsync());
    Dump("signature requests", await formable.SignatureRequests.ListAsync());
    Dump("redline requests", await formable.RedlineRequests.ListAsync());

    if (args.Length == 0)
    {
        Console.Error.WriteLine("Pass a PDF, DOC, or DOCX to upload a template and create a test signature request:");
        Console.Error.WriteLine("  dotnet run --project examples/Quickstart -- ./agreement.pdf");
        return 0;
    }

    var path = args[0];
    var template = await formable.Templates.CreateAsync(path, [new TemplateSignerRole("Client", 0)]);
    Dump("template", template);

    var edit = await formable.Templates.CreateEditUrlAsync(template.TemplateId);
    Dump("edit url", edit);

    var signerEmail = Environment.GetEnvironmentVariable("FORMABLE_SIGNER_EMAIL") ?? "signer@example.com";
    var embedded = await formable.SignatureRequests.CreateEmbeddedAsync(
        new CreateSignatureRequest(
            template.TemplateId,
            [new Signer(signerEmail, "Jane Doe", "Client")],
            TestMode: true));
    Dump("embedded signature request", embedded);

    var signer = embedded.Signers[0];
    Dump("signing url", await formable.SignatureRequests.CreateSigningUrlAsync(signer.RecipientSignatureId));
    Dump("signature request", await formable.SignatureRequests.GetAsync(embedded.SignatureRequestId));
    return 0;
}
catch (FormableException error)
{
    Console.Error.WriteLine($"{error.Status} {error.Message}");
    return 1;
}

static void Dump(string label, object value)
{
    Console.WriteLine($"=== {label} ===");
    Console.WriteLine(value);
    Console.WriteLine();
}
