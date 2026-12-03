using System.Collections.Concurrent;
using System.Security.Cryptography;
using MudEstoque.Services.Interfaces;

namespace MudEstoque.Services.Implementations
{
    public class LoginTokenService : ILoginTokenService
    {
        private class TokenEntry
        {
            public required string UserId { get; set; }
            public bool RememberMe { get; set; }
            public DateTime ExpiresAt { get; set; }
        }

        private readonly ConcurrentDictionary<string, TokenEntry> _tokens = new();

        public string GenerateToken(string userId, bool rememberMe = false)
        {
            CleanExpiredTokens();

            byte[] randomBytes = new byte[32];
            RandomNumberGenerator.Fill(randomBytes);
            string token = Convert.ToHexString(randomBytes);

            var entry = new TokenEntry
            {
                UserId = userId,
                RememberMe = rememberMe,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2)
            };

            _tokens[token] = entry;
            return token;
        }

        public bool ValidateAndConsumeToken(string userId, string token, out bool rememberMe)
        {
            rememberMe = false;
            CleanExpiredTokens();

            if (_tokens.TryRemove(token, out var entry))
            {
                if (entry.UserId == userId && entry.ExpiresAt >= DateTime.UtcNow)
                {
                    rememberMe = entry.RememberMe;
                    return true;
                }
            }

            return false;
        }

        private void CleanExpiredTokens()
        {
            var now = DateTime.UtcNow;
            foreach (var kvp in _tokens)
            {
                if (kvp.Value.ExpiresAt < now)
                {
                    _tokens.TryRemove(kvp.Key, out _);
                }
            }
        }
    }
}
