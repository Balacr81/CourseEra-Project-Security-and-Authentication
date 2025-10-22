using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using MyApp.Services;
using MyApp.Validators;

namespace MyApp.Endpoints
{
    public static class SubmitEndpoints
    {
        // Map submit endpoint(s) into an endpoint route builder (modular MapGroup usage).
        public static void MapSubmitEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/submit");

            // POST /api/submit
            group.MapPost("/", async ([FromBody] UserInput input, TokenService tokenService) =>
            {
                // Manual validation using Validator.TryValidateObject via InputValidator helper.
                // We return a structured error response so clients can programmatically handle validation issues.
                if (!InputValidator.TryValidate(input, out var errors))
                {
                    // Structured error response: dictionary of field -> array of messages
                    return Results.ValidationProblem(errors.ToDictionary(kvp => kvp.Key == "__global__" ? string.Empty : kvp.Key, kvp => kvp.Value));
                }

                // Simulate SQL-safe sanitization by removing potentially dangerous characters.
                // This is a defensive measure when building SQL strings (prefer parameterized queries always).
                // We remove characters commonly abused in SQL injection for demonstration purposes.
                string Sanitize(string s) => s is null ? string.Empty : Regex.Replace(s, @"[;'\-\""\/*\\%<>]", string.Empty);

                var safeName = Sanitize(input.Name ?? string.Empty);
                var safeEmail = Sanitize(input.Email ?? string.Empty);

                // For demo return a token and the sanitized data.
                var token = tokenService.GenerateToken(safeEmail, new[] { "User" });

                // Response intentionally excludes raw password for security.
                return Results.Ok(new
                {
                    message = "Submission accepted (sanitized).",
                    data = new { Name = safeName, Email = safeEmail, Age = input.Age },
                    token
                });
            }).WithName("SubmitData");
        }
    }
}