using System.Net;
using System.Text.Json;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;

namespace TopFive.API.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (ApiException ex)
        {
            await WriteApiErrorAsync(context, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception. RequestId={RequestId}", context.Items["X-Request-Id"]);
            await WriteAsync(context, HttpStatusCode.InternalServerError,
                new ApiErrorResponse("Erro interno inesperado.", "INTERNAL_SERVER_ERROR"));
        }
    }

    private static Task WriteApiErrorAsync(HttpContext context, ApiException ex)
    {
        var status = ex switch
        {
            BadRequestException => HttpStatusCode.BadRequest,
            NotFoundException => HttpStatusCode.NotFound,
            ConflictException => HttpStatusCode.Conflict,
            ExternalDependencyException => HttpStatusCode.InternalServerError,
            _ => HttpStatusCode.InternalServerError
        };

        return WriteAsync(context, status, new ApiErrorResponse(ex.Message, ex.Code));
    }

    private static async Task WriteAsync(HttpContext context, HttpStatusCode statusCode, ApiErrorResponse error)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var json = JsonSerializer.Serialize(error, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}