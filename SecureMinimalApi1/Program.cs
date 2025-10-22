using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MyApp.Extensions;
using MyApp.Endpoints;
using MyApp.Middleware;
using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure JWT settings (for demo only - in production store secrets securely)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_demo_key_123!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MyAppIssuer";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MyAppAudience";

// Add services
builder.Services.AddEndpointsApiExplorer(); // Minimal API explorer
builder.Services.AddControllers(); // To support attribute-based controllers
builder.Services.AddSingleton(new TokenService(jwtKey, jwtIssuer, jwtAudience)); // simple token service

// Configure authentication and authorization (JWT)
MyApp.Extensions.ServiceExtensions.AddJwtAuthentication(builder.Services, jwtKey, jwtIssuer, jwtAudience);

// Define role-based policies
builder.Services.AddAuthorization(options =>
{
    // Admin policy requires the Admin role
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
    // Manager policy requires Manager or Admin
    options.AddPolicy("ManagerPolicy", policy => policy.RequireRole("Manager", "Admin"));
    // Default user policy
    options.AddPolicy("UserPolicy", policy => policy.RequireRole("User", "Manager", "Admin"));
});

// Add Swagger with JWT support
MyApp.Extensions.ServiceExtensions.AddSwaggerWithJwt(builder.Services);

// Add request-logging middleware registration helper
// (middleware itself is registered in the pipeline below)

var app = builder.Build();

// Use middleware to log requests to a file (bonus)
app.UseRequestLogging();

// Use HTTPS redirection
app.UseHttpsRedirection();

// Enable authentication & authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Enable Swagger UI with JWT input
app.UseSwagger();
app.UseSwaggerUI();

// Modular routing using MapGroup
var api = app.MapGroup("/api");

// Map submit endpoint(s)
api.MapSubmitEndpoints();

// Example admin group protected by policy (RequireAuthorization)
var adminGroup = app.MapGroup("/admin").RequireAuthorization("AdminPolicy");
adminGroup.MapGet("/data", (ClaimsPrincipal user) =>
{
    // This endpoint is protected via the AdminPolicy (role-based).
    // Additional per-endpoint checks can be done using ClaimsPrincipal.
    var name = user.Identity?.Name ?? "unknown";
    return Results.Ok(new { message = $"Secure admin data for {name}", timestamp = DateTime.UtcNow });
}).WithName("GetAdminData");

// Attribute-protected controller endpoints (demonstrates [Authorize] attribute usage)
app.MapControllers();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// Expose Program for WebApplicationFactory in tests
public partial class Program { }
