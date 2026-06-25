using System.Net;

namespace SimpleBlogApi.Domain.Exceptions;

public static class ExceptionStatusCodes
{
    private static readonly Dictionary<Type, HttpStatusCode> _exceptionStatusCodes = new()
    {
        { typeof(BlogPostNotFoundException), HttpStatusCode.NotFound },
    };

    public static HttpStatusCode GetExceptionStatusCode(Exception exception)
    {
        var exceptionFound = _exceptionStatusCodes.TryGetValue(
            exception.GetType(),
            out HttpStatusCode statusCode
        );

        return exceptionFound
            ? statusCode
            : HttpStatusCode.InternalServerError;
    }
}
