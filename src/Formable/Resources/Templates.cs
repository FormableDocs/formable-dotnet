using Formable.Internal;

namespace Formable;

public sealed class Templates
{
    private readonly FormableHttpClient _http;

    internal Templates(FormableHttpClient http)
    {
        _http = http;
    }

    public async Task<CreateTemplateResponse> CreateAsync(
        string path,
        IEnumerable<TemplateSignerRole>? signerRoles = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        return await CreateAsync(bytes, System.IO.Path.GetFileName(path), signerRoles, cancellationToken)
            .ConfigureAwait(false);
    }

    public Task<CreateTemplateResponse> CreateAsync(
        byte[] file,
        string filename,
        IEnumerable<TemplateSignerRole>? signerRoles = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);
        return PostTemplateAsync(file, filename, signerRoles, cancellationToken);
    }

    public async Task<CreateTemplateResponse> CreateAsync(
        Stream file,
        string filename,
        IEnumerable<TemplateSignerRole>? signerRoles = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        return await PostTemplateAsync(buffer.ToArray(), filename, signerRoles, cancellationToken)
            .ConfigureAwait(false);
    }

    public Task<TemplateEditUrlResponse> CreateEditUrlAsync(
        string templateId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(templateId);
        return _http.PostAsync<TemplateEditUrlResponse>(Paths.TemplateEditUrl(templateId), cancellationToken);
    }

    private async Task<CreateTemplateResponse> PostTemplateAsync(
        byte[] file,
        string filename,
        IEnumerable<TemplateSignerRole>? signerRoles,
        CancellationToken cancellationToken)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(file), "file", filename);
        form.Add(new StringContent(filename), "filename");
        if (signerRoles != null)
        {
            form.Add(new StringContent(Json.Serialize(signerRoles.ToList())), "signer_roles");
        }

        return await _http
            .PostFormAsync<CreateTemplateResponse>(Paths.Templates(), form, cancellationToken)
            .ConfigureAwait(false);
    }
}
