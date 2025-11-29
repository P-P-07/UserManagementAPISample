using UserManagementAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;       // ✅ SecurityToken lives here
using System.IdentityModel.Tokens.Jwt;      // ✅ JwtSecurityTokenHandler lives here
using System.Text;
using UserManagementAPI.Middleware; // ✅ Import your middleware extensions


var builder = WebApplication.CreateBuilder(args);

// ✅ Add Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "TechHiveSolutions",
            ValidAudience = "TechHiveSolutionsUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey12345_SuperSecretKey12345"))
        };
    });

// Register services
builder.Services.AddSingleton<UserService>();
builder.Services.AddControllers();

// Add Swagger for easy testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
// ✅ Middleware pipeline
//app.UseAuthentication();           // JWT authentication
app.UseErrorHandling();             // Centralized error handling
app.UseCustomAuthentication(); // ✅ Custom authentication middleware
app.UseLoggingMiddleware();   // Log requests/responses

app.UseAuthorization();

app.MapControllers();

app.Run();
