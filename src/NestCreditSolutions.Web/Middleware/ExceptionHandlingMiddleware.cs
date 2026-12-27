using NestCreditSolutions.Application.Exceptions;

namespace NestCreditSolutions.Web.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        LogException(context, exception);

        if (context.Response.HasStarted)
        {
            _logger.LogWarning(
                "The response has already started. Exception response cannot be written.");

            throw exception;
        }

        context.Response.Clear();

        var statusCode = GetStatusCode(exception);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = GetSafeErrorMessage(exception),
            statusCode
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private void LogException(
        HttpContext context,
        Exception exception)
    {
        if (exception is ApplicationExceptionBase)
        {
            _logger.LogWarning(
                exception,
                "Application exception occurred. Request: {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            return;
        }

        _logger.LogError(
            exception,
            "Unhandled system exception occurred. Request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path);
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            NotFoundException =>
                StatusCodes.Status404NotFound,

            ValidationException =>
                StatusCodes.Status400BadRequest,

            BusinessRuleException =>
                StatusCodes.Status400BadRequest,

            _ =>
                StatusCodes.Status500InternalServerError
        };
    }

    private static string GetSafeErrorMessage(Exception exception)
    {
        return exception switch
        {
            NotFoundException =>
                exception.Message,

            ValidationException =>
                exception.Message,

            BusinessRuleException =>
                exception.Message,

            _ =>
                "An unexpected error occurred. Please try again later."
        };
    }
}