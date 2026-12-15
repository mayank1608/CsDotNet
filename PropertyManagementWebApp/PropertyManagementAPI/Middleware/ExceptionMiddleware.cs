using System.Text.Json;
using PropertyManagementAPI.Exceptions;

namespace PropertyManagementAPI.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly Ilogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                ex);

            // context.Response.ContentType = "application/json";
            // int statusCode = 500;

            // var response = new
            // {
            //     StatusCode = 500,
            //     Message = "An unexpected error occurred."
            // };

            // await context.Response.WriteAsJsonAsync(response);
        }
    }

    private static Task HandleExceptionAsync(
        HttpContext context,
        Exception ex)
    {
        context.Response.ContentType =
            "application/json";

        int statusCode = StatusCodes.Status500InternalServerError;
        string message = "An unexpected error occurred.";

        switch (ex)
        {
            case NotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                break;

            case BadRequestException:
                statusCode = StatusCodes.Status400BadRequest;
                break;

            case UnauthorizedException:
                statusCode = StatusCodes.Status401BadRequest;
                break;
        }

        context.Response.StatusCode = statusCode;

        var response = new
        {
            StatusCode = statusCode,
            Message = ex.Message ?? message
        };

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}