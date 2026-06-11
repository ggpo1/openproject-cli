using System.Net;
using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Api;

public sealed class OpenProjectApiException : Exception
{
    public OpenProjectApiException(
        HttpStatusCode statusCode,
        string message,
        ApiErrorResponse? error = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Error = error;
    }

    public HttpStatusCode StatusCode { get; }

    public ApiErrorResponse? Error { get; }
}
