using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using MyApp.Services;
using Xunit;
using FluentAssertions;

namespace SecurityTests
{
    public class SecurityTests : IClassFixture<ProgramTestFactory>
    {
        private readonly ProgramTestFactory _factory;

        public SecurityTests(ProgramTestFactory factory) => _factory = factory;

        [Fact]
        public async Task Unauthenticated_Profile_Returns_401()
        {
            var client = _factory.CreateClient();
            var resp = await client.GetAsync("/protected/profile");
            resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Submit_Returns_Token_And_Profile_Authorized()
        {
            var client = _factory.CreateClient();

            var payload = new
            {
                Name = "Test User",
                Email = "test@example.com",
                Age = 30,
                Password = "P@ssw0rd!"
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var submitResp = await client.PostAsync("/api/submit", content);
            submitResp.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await submitResp.Content.ReadAsStringAsync());
            var token = doc.RootElement.GetProperty("token").GetString();
            token.Should().NotBeNullOrEmpty();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var profileResp = await client.GetAsync("/Protected/profile");
            profileResp.EnsureSuccessStatusCode();

            using var profileDoc = JsonDocument.Parse(await profileResp.Content.ReadAsStringAsync());
            profileDoc.RootElement.GetProperty("user").GetString().Should().Be("test@example.com");
            var roles = profileDoc.RootElement.GetProperty("roles").EnumerateArray().Select(e => e.GetString()).ToArray();
            roles.Should().Contain("User");
        }

        [Fact]
        public async Task AdminEndpoint_ForbiddenForUser_ButAllowedForAdmin()
        {
            var client = _factory.CreateClient();

            // Get a normal user token via submit
            var payload = new { Name = "User", Email = "user@example.com", Age = 25, Password = "x" };
            var submitResp = await client.PostAsync("/api/submit", new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));
            submitResp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await submitResp.Content.ReadAsStringAsync());
            var userToken = doc.RootElement.GetProperty("token").GetString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

            var forbiddenResp = await client.GetAsync("/Protected/admincheck");
            forbiddenResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // Create an admin token using the app's TokenService directly from DI
            using var scope = _factory.Services.CreateScope();
            var ts = scope.ServiceProvider.GetRequiredService<TokenService>();
            var adminToken = ts.GenerateToken("admin@example.com", new[] { "Admin" });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            var adminResp = await client.GetAsync("/Protected/admincheck");
            adminResp.EnsureSuccessStatusCode();
        }
    }
}