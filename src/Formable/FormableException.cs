namespace Formable;

/// <summary>
/// Thrown for any non-2xx response from the Formable API.
/// </summary>
public sealed class FormableException : Exception
{
    public FormableException(string message, int status, object? body)
        : base(message)
    {
        Status = status;
        Body = body;
    }

    /// <summary>HTTP status code returned by the API.</summary>
    public int Status { get; }

    /// <summary>Parsed response body, when the server returned JSON.</summary>
    public object? Body { get; }
}
