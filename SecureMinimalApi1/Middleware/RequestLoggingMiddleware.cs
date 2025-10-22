using System.Text;
using System.Text.Json;

namespace MyApp.Middleware
{
    // Middleware to log requests to a file while redacting sensitive fields (passwords, tokens).
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logFilePath;
        private static readonly object _fileLock = new();

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
            var logDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logDir);
            _logFilePath = Path.Combine(logDir, "requests.log");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sb = new StringBuilder();
            sb.AppendLine("---- Request Start ----");
            sb.AppendLine($"Timestamp: {DateTime.UtcNow:O}");
            sb.AppendLine($"Method: {context.Request.Method}");
            sb.AppendLine($"Path: {context.Request.Path + context.Request.QueryString}");
            sb.AppendLine($"Remote: {context.Connection.RemoteIpAddress}");

            // Read and redact request body if JSON
            if (context.Request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                var redacted = RedactSensitiveJson(body);
                sb.AppendLine("Body: " + redacted);
            }
            else
            {
                sb.AppendLine("Body: <not logged>");
            }

            lock (_fileLock)
            {
                File.AppendAllText(_logFilePath, sb.ToString());
            }

            await _next(context);

            lock (_fileLock)
            {
                File.AppendAllText(_logFilePath, $"Response Status: {context.Response.StatusCode}{Environment.NewLine}{Environment.NewLine}");
            }
        }

        // Very small JSON redactor that removes common sensitive fields values.
        private static string RedactSensitiveJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return string.Empty;

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement.Clone();
                var dict = new Dictionary<string, object?>();
                if (root.ValueKind == JsonValueKind.Object)
                {
                    foreach (var prop in root.EnumerateObject())
                    {
                        var nameLower = prop.Name.ToLowerInvariant();
                        if (nameLower.Contains("password") || nameLower.Contains("token") || nameLower.Contains("secret"))
                        {
                            dict[prop.Name] = "***REDACTED***";
                        }
                        else
                        {
                            dict[prop.Name] = prop.Value.ValueKind switch
                            {
                                JsonValueKind.String => prop.Value.GetString(),
                                JsonValueKind.Number => prop.Value.GetRawText(),
                                JsonValueKind.True => true,
                                JsonValueKind.False => false,
                                _ => prop.Value.GetRawText()
                            };
                        }
                    }
                    return JsonSerializer.Serialize(dict);
                }

                return "<non-object json>";
            }
            catch
            {
                return "<invalid json>";
            }
        }
    }
}