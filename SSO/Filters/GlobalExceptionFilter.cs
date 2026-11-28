using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace SSO.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            // Handle the exception using the custom method
            HandleExceptionAsync(context.HttpContext, context.Exception, _logger);

            context.ExceptionHandled = true; // Mark the exception as handled
        }

        private static void HandleExceptionAsync(HttpContext context, Exception exception, ILogger<GlobalExceptionFilter> logger)
        {
            HttpStatusCode statusCode;
            string message;

            switch (exception)
            {
                case ArgumentNullException:
                    statusCode = HttpStatusCode.NotFound;
                    message = "Resource not found.";
                    logger.LogWarning(exception, message, exception.Message);
                    break;
                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = exception.Message;
                    logger.LogWarning(exception, message, exception.Message);
                    break;
                case ArgumentException:
                    statusCode = ((ArgumentException)exception).ParamName == "Forbidden"
                        ? HttpStatusCode.Forbidden
                        : HttpStatusCode.BadRequest;

                    message = exception.Message;
                    logger.LogWarning(exception, message, exception.Message);
                    break;
                case DbUpdateException:
                    statusCode = HttpStatusCode.Conflict;
                    message = exception.Message;
                    logger.LogWarning(exception, message, exception.Message);
                    break;
                case InvalidOperationException:
                    statusCode = exception.Message.Contains("OTP") ? HttpStatusCode.Accepted : HttpStatusCode.Unauthorized;
                    message = exception.Message;
                    logger.LogWarning(exception, message, exception.Message);
                    break;
                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    message = "An unexpected error occurred.";
                    logger.LogError(exception, message, exception.Message);
                    break;
            }

            var response = new { error = message };
            var responseJson = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            context.Response.WriteAsync(responseJson);
        }
    }
}
