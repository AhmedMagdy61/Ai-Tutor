using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Gradutionproject.AuthServices;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Gradutionproject.Tests
{
    // These tests check TokenService, the class that creates JWT login tokens.
    // They need no database and no internet.
    public class TokenServiceTests
    {
        // Builds a TokenService with fake settings (not your real appsettings).
        private static TokenService CreateService()
        {
            var settings = new Dictionary<string, string>
            {
                { "Jwt:Key", "this-is-a-test-key-with-at-least-32-characters!" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" }
            };
            IConfiguration config = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
            return new TokenService(config);
        }

        // Reads the token text back into an object so we can inspect it.
        private static JwtSecurityToken Read(string tokenText)
        {
            return new JwtSecurityTokenHandler().ReadJwtToken(tokenText);
        }

        [Fact]
        public void GenerateToken_ReturnsNonEmptyJwt()
        {
            var token = CreateService().GenerateToken("ahmed");

            Assert.False(string.IsNullOrWhiteSpace(token));
            // A JWT always has 3 parts separated by dots: header.payload.signature
            Assert.Equal(3, token.Split('.').Length);
        }

        [Fact]
        public void GenerateToken_ContainsTheUsername()
        {
            var jwt = Read(CreateService().GenerateToken("ahmed"));

            var name = jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value;
            Assert.Equal("ahmed", name);
        }

        [Fact]
        public void GenerateToken_ContainsAdminRole()
        {
            var jwt = Read(CreateService().GenerateToken("ahmed"));

            var role = jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value;
            Assert.Equal("Admin", role);
        }

        [Fact]
        public void GenerateToken_HasIssuerAndAudienceFromConfig()
        {
            var jwt = Read(CreateService().GenerateToken("ahmed"));

            Assert.Equal("TestIssuer", jwt.Issuer);
            Assert.Contains("TestAudience", jwt.Audiences);
        }

        [Fact]
        public void GenerateToken_ExpiresInAboutOneHour()
        {
            var jwt = Read(CreateService().GenerateToken("ahmed"));

            var minutesLeft = (jwt.ValidTo - DateTime.UtcNow).TotalMinutes;
            // Allow a small margin so the test is not flaky.
            Assert.InRange(minutesLeft, 55, 65);
        }
    }
}
