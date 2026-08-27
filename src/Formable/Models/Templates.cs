namespace Formable;

public sealed record TemplateSignerRole(string Name, int Order);

public sealed record TemplateEditUrlResponse(string EditUrl, string ExpiresAt);

public sealed record CreateTemplateResponse(string TemplateId, TemplateEditUrlResponse? EditTemplateAccess);
