using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace ILoggerExceptionHandling.Middleware
{
    public class CombinedLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CombinedLoggingMiddleware> _logger;

        public CombinedLoggingMiddleware(RequestDelegate next, ILogger<CombinedLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            string method = context.Request.Method;
            string path = context.Request.Path;
            string query = context.Request.QueryString.ToString();
            string? requestBody = null;

            // Buffer and read request body (optional; for small bodies only)
            if (context.Request.ContentLength > 0 ||
                method == HttpMethods.Post || method == HttpMethods.Put || method == HttpMethods.Patch)
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            _logger.LogInformation("Incoming request {Method} {Path}{Query} Body: {BodyShort}",
                method, path, query, Truncate(requestBody, 300));

            try
            {
                await _next(context);

                sw.Stop();
                context.Response.Headers["X-Response-Time-ms"] = sw.ElapsedMilliseconds.ToString();

                _logger.LogInformation("Outgoing response {Method} {Path} {StatusCode} in {Elapsed}ms",
                    method, path, context.Response.StatusCode, sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                sw.Stop();
                context.Response.Headers["X-Response-Time-ms"] = sw.ElapsedMilliseconds.ToString();

                // Map exception type -> status
                var status = ex switch
                {
                    KeyNotFoundException => StatusCodes.Status404NotFound,
                    ArgumentException => StatusCodes.Status400BadRequest,
                    DivideByZeroException => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status500InternalServerError
                };

                // Log error with request context and exception
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}{Query}; RequestBody: {BodyShort}",
                    method, path, query, Truncate(requestBody, 300));

                // If response already started, rethrow
                if (context.Response.HasStarted) throw;

                var payload = new
                {
                    statusCode = status,
                    message = ex.Message,
                    exceptionType = ex.GetType().Name,
                    request = new { method, path, query, body = TryParseJsonOrRaw(requestBody) },
                    elapsedMs = sw.ElapsedMilliseconds
                };

                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = status;
                var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
                await context.Response.WriteAsync(json);
            }
        }

        private static object? TryParseJsonOrRaw(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            try { return JsonSerializer.Deserialize<object>(raw); }
            catch { return Truncate(raw, 1000); }
        }

        private static string? Truncate(string? s, int max)
        {
            if (s is null) return null;
            return s.Length <= max ? s : s.Substring(0, max) + "...";
        }
    }

    public static class CombinedLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseCombinedLogging(this IApplicationBuilder app) =>
            app.UseMiddleware<CombinedLoggingMiddleware>();
    }
}
