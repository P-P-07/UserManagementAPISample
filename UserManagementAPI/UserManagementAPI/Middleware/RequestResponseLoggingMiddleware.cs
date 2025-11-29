// Middleware/RequestResponseLoggingMiddleware.cs

//Logging Middleware (Auditing)
//Log all incoming requests and outgoing responses for auditing purposes.

// Middleware/LoggingMiddleware.cs
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Log incoming request
            var method = context.Request.Method;
            var path = context.Request.Path;
            Console.WriteLine($"[Request] {method} {path}");

            // Call the next middleware in the pipeline
            await _next(context);

            // Log outgoing response
            var statusCode = context.Response.StatusCode;
            Console.WriteLine($"[Response] {method} {path} => {statusCode}");
        }
    }

    // Extension method for cleaner registration
    public static class LoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseLoggingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoggingMiddleware>();
        }
    }
}

/* 
// Middleware/RequestResponseLoggingMiddleware.cs
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine($"[Request] {context.Request.Method} {context.Request.Path}");
            await _next(context);
            Console.WriteLine($"[Response] {context.Request.Method} {context.Request.Path} => {context.Response.StatusCode}");
        }
    }

    // ✅ Extension method
    public static class RequestResponseLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
        }
    }
}




// Sample output
// [Request] GET /api/users
// [Response] GET /api/users => 200

// [Request] POST /api/users
// [Response] POST /api/users => 201

// [Request] GET /api/users/99
// [Response] GET /api/users/99 => 404
 */