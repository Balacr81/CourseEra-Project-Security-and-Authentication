using MyApp.Middleware;

namespace MyApp.Extensions
{
    public static class MiddlewareExtensions
    {
        // Extension used in Program.cs to enable request logging middleware.
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestLoggingMiddleware>();
        }

        // If using WebApplication directly, provide overload that returns WebApplication for chaining.
        public static WebApplication UseRequestLogging(this WebApplication app)
        {
            app.UseMiddleware<RequestLoggingMiddleware>();
            return app;
        }
    }
}