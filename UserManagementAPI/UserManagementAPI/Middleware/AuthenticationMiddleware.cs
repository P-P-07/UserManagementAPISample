// Middleware/AuthenticationMiddleware.cs
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;       // ✅ SecurityToken lives here
using System.IdentityModel.Tokens.Jwt;      // ✅ JwtSecurityTokenHandler lives here
using System.Text;
using System.Linq;


namespace UserManagementAPI.Middleware
{
        public static class AuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthenticationMiddleware>();
        }
    }


    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _secretKey = "SuperSecretKey12345_SuperSecretKey12345"; // 🔒 Move to config in production

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // ✅ Skip authentication for login endpoint
            if (context.Request.Path.StartsWithSegments("/api/auth/login"))
            {
                await _next(context);
                return;
            }

            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("{\"error\":\"Unauthorized. Token is missing.\"}");
                return;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = "TechHiveSolutions",
                    ValidAudience = "TechHiveSolutionsUsers",
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                await _next(context); // ✅ Token is valid
            }
            catch
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("{\"error\":\"Unauthorized. Invalid token.\"}");
            }
        }

 
 
 
    }

    
}


// Example Behavior
// Valid Token → Request proceeds to controller.

// Missing Token → Response:

// json
// { "error": "Unauthorized. Token is missing." }
// Invalid/Expired Token → Response:

// json
// { "error": "Unauthorized. Invalid token." }