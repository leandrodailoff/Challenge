using System.Net;
using System.Text.Json;

namespace WebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            string message = ex.Message;

            switch (ex)
            {
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest; 
                    break;
                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound; 
                    break;
                default:
                    statusCode = HttpStatusCode.InternalServerError; 
                    message = "Error interno del servidor";
                    break;
            }

            var result = JsonSerializer.Serialize(new
            {
                status = (int)statusCode,
                message
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            await context.Response.WriteAsync(result);
        }
    }
}
