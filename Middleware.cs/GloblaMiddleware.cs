using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace ECommerceBackend.Middleware
{
    public class GlobalExceptionMiddleware
    {   
        // midleware global
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            int statusCode;
            string message;

            switch (ex)
            {
                case ArgumentNullException:
                case ArgumentException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = "Invalid request data";
                    break;

                case UnauthorizedAccessException:
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized access";
                    break;

                case KeyNotFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;
                    message = "Resource not found";
                    break;

                case TimeoutException:
                    statusCode = (int)HttpStatusCode.RequestTimeout;
                    message = "Request timeout";
                    break;

                case InvalidOperationException:
                    statusCode = (int)HttpStatusCode.Conflict;
                    message = "Invalid operation";
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    message = "Internal server error";
                    break;
            }

            response.StatusCode = statusCode;

            var result = JsonSerializer.Serialize(new
            {
                status = statusCode,
                error = message,
                detail = ex.Message 
            });

            return response.WriteAsync(result);
        }
    }
}