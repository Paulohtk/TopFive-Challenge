using System.Diagnostics;

namespace TopFive.API.Middlewares;

public sealed class RequestIdMiddleware
{
    private const string HeaderName = "X-Request-Id";
    private readonly RequestDelegate _next;

    public RequestIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = context.Request.Headers.TryGetValue(HeaderName, out var val) && !string.IsNullOrWhiteSpace(val)
            ? val.ToString()
            : Activity.Current?.Id ?? Guid.NewGuid().ToString();

        context.Items[HeaderName] = requestId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = requestId;
            return Task.CompletedTask;
        });

        await _next(context);
    }
}