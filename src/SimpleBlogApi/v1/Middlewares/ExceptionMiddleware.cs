using FluentValidation;
using SimpleBlogApi.Application.DTOs.Common;
using SimpleBlogApi.Domain.Base;
using SimpleBlogApi.Domain.Exceptions;
using System.Text.Json;

namespace SimpleBlogApi.v1.Middlewares;

public class ExceptionMiddleware(
    RequestDelegate next,
    ILogger<ExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var statusCode = ex is ValidationException
            ? StatusCodes.Status400BadRequest
            : (int)ExceptionStatusCodes.GetExceptionStatusCode(ex);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        logger.LogError(ex, "An error occurred while processing the request at {Url}", context.Request.Path);

        var errorResponse = ex switch
        {
            ValidationException validationEx => CreateValidationErrorResponse(validationEx),
            BaseException baseEx => CreateBaseErrorResponse(baseEx),
            _ => CreateGenericErrorResponse(ex)
        };

        var result = JsonSerializer.Serialize(errorResponse);

        await context.Response.WriteAsync(result);
    }

    private static ErrorResponseDTO CreateValidationErrorResponse(ValidationException validationEx)
        => new()
        {
            Type = nameof(ValidationException),
            Error = "Invalid input data",
            Detail = string.Join(", ", validationEx.Errors.Select(e => e.ErrorMessage))
        };

    private static ErrorResponseDTO CreateBaseErrorResponse(BaseException baseEx)
        => new()
        {
            // Domain exceptions are expected outcomes (e.g. not found), so the
            // message alone is enough; no stack trace is exposed.
            Type = baseEx.GetType().Name,
            Error = baseEx.Message,
            Detail = string.Empty
        };

    private static ErrorResponseDTO CreateGenericErrorResponse(Exception ex)
        => new()
        {
            Type = nameof(Exception),
            Error = "An unexpected error occurred. Please try again later.",
            Detail = IsDiagnosticEnvironment ? ex.StackTrace : string.Empty
        };

    private static bool IsDiagnosticEnvironment =>
        string.Equals(EnvironmentName, "Development", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(EnvironmentName, "Homologation", StringComparison.OrdinalIgnoreCase);

    private static readonly string? EnvironmentName =
        Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
}
