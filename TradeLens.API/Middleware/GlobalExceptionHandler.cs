using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TradeLens.Application;

namespace TradeLens.API
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
                                                    CancellationToken cancellationToken)
        {
            // Expected errors (wrong password, validation, and so on): send the message as is
            if (exception is AppException appException)
            {
                _logger.LogWarning("Request rejected on {Method} {Path}: {Message}",
                    context.Request.Method, context.Request.Path, appException.Message);

                context.Response.StatusCode = appException.StatusCode;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = appException.StatusCode,
                    Title = appException.Message,
                    Instance = context.Request.Path
                }, cancellationToken);
                return true;
            }

            // Unexpected errors: full details go to the log, never to the client
            _logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Something went wrong on the server. Please try again.",
                Detail = _env.IsDevelopment() ? exception.Message : null,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}