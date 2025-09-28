using System.Diagnostics;
using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Sportify.Api.Middlewares;

/// <summary>
/// Global exception handler. Hataları RFC7807 ProblemDetails ile döner.
/// UI tarafına özel detay vermeden, log'a tüm ayrıntıyı yazar.
/// </summary>
public sealed class ProblemDetailsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProblemDetailsMiddleware> _logger;

    public ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        try
        {
            await _next(context);
        }
        catch (ValidationException vex)
        {
            // FluentValidation özel durumu: 400
            _logger.LogWarning(vex, "Validation error. TraceId: {TraceId}", traceId);

            var pd = new ValidationProblemDetails(vex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Title = "Validation failed",
                Status = (int)HttpStatusCode.BadRequest,
                Type = "https://tools.ietf.org/html/rfc7807",
                Instance = context.Request.Path,
                Detail = "One or more validation errors occurred.",
            };
            pd.Extensions["traceId"] = traceId;

            context.Response.StatusCode = pd.Status ?? 400;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(pd));
        }
        catch (Exception ex)
        {
            // Beklenmeyen hata: 500
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", traceId);

            var pd = new ProblemDetails
            {
                Title = "An unexpected error occurred",
                Status = (int)HttpStatusCode.InternalServerError,
                Type = "https://tools.ietf.org/html/rfc7807",
                Instance = context.Request.Path,
                Detail = "Please contact support with the provided trace id."
            };
            pd.Extensions["traceId"] = traceId;

            context.Response.StatusCode = pd.Status ?? 500;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(pd));
        }
    }
}
