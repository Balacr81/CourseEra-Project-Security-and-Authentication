using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace SecurityTests
{
    // Custom factory that injects a deterministic long JWT key and standard issuer/audience.
    public class ProgramTestFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, conf) =>
            {
                conf.AddInMemoryCollection(new Dictionary<string, string>
                {
                    // Must be 32+ bytes (for HMAC-SHA256). Use a deterministic test key.
                    ["Jwt:Key"] = "ThisIsA32ByteLongTestKeyForJwt1234!",
                    ["Jwt:Issuer"] = "MyAppIssuer",
                    ["Jwt:Audience"] = "MyAppAudience"
                });
            });
        }
    }
}