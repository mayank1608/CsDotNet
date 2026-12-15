public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        if (!context.Request.Headers
            .TryGetValue("x-api-key",
                         out var apiKey))
        {
            context.Response.StatusCode = 401;

            await context.Response.WriteAsync(
                "API Key Missing");

            return; // Short-Circuiting a Request. The controller never executes.
        }

        if (apiKey != "abc123")
        {
            context.Response.StatusCode = 401;

            await context.Response.WriteAsync(
                "Invalid API Key");

            return; // Short-Circuiting a Request. The controller never executes.
        }

        await _next(context);
    }
}