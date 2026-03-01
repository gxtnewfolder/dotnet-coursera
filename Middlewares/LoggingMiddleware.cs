using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace UserApi.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("Handling request: " + context.Request.Method + " " + context.Request.Path);
            
            var stopwatch = Stopwatch.StartNew();
            await _next(context);
            stopwatch.Stop();

            _logger.LogInformation("Finished handling request with response code: " + context.Response.StatusCode + " in " + stopwatch.ElapsedMilliseconds + "ms");
        }
    }
}
