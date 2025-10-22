using System;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MyApp.Extensions
{
    public static class JwtExtensions
    {
        // Creates a SymmetricSecurityKey from a configuration key (Base64 preferred, falls back to UTF8).
        // Throws if the key is shorter than 32 bytes (256 bits).
        public static SymmetricSecurityKey CreateSymmetricSecurityKey(string key)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentNullException(nameof(key));

            byte[] keyBytes;
            try
            {
                keyBytes = Convert.FromBase64String(key);
            }
            catch
            {
                keyBytes = Encoding.UTF8.GetBytes(key);
            }

            if (keyBytes.Length < 32)
            {
                throw new ArgumentException("JWT signing key is too short. Provide at least 256 bits (32 bytes). Use a 32+ byte random key (Base64 recommended).", nameof(key));
            }

            return new SymmetricSecurityKey(keyBytes);
        }

        // Helper to create TokenValidationParameters consistently with the signing key used elsewhere.
        public static TokenValidationParameters CreateTokenValidationParameters(string key, string issuer, string audience)
        {
            var signingKey = CreateSymmetricSecurityKey(key);

            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        }
    }
}