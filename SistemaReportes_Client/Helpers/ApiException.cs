using System.Net;

namespace SistemaReportes_Client.Helpers;

public sealed class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public IReadOnlyList<string> Messages { get; }
    public string UserMessage => Messages.Count > 0 ? string.Join(Environment.NewLine, Messages) : Message;

    public ApiException(HttpStatusCode statusCode, IEnumerable<string> messages)
        : base(string.Join(" ", messages))
    {
        StatusCode = statusCode;
        Messages = messages.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
    }
}
