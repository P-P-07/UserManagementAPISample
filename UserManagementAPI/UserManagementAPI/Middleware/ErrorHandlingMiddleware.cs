// Middleware/ErrorHandlingMiddleware.cs
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;


//Global Error Handling Middleware
//Enforce standardized error handling across all endpoints.
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Continue down the pipeline
                await _next(context);
            }
            catch (Exception)
            {
                // Catch unhandled exceptions
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var errorResponse = new { error = "Internal server error." };

                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }
        }
    }

    // Extension method for clean registration
    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}


// If an unhandled exception occurs, the client will receive:

// json
// {
//   "error": "Internal server error."
// }