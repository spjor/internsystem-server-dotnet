using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using KronbarAPI.Data;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KronbarAPI.Services
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(string userPhone, string tokenPurpose);
        Task<bool> ValidateTokenAsync(string token, string tokenPurpose);
        Task RevokeTokenAsync(string token);
    }

    public class TokenService : ITokenService
    {
        private readonly KronbarContext _context;
        private readonly ILogger<TokenService> _logger;

        public TokenService(KronbarContext context, ILogger<TokenService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> GenerateTokenAsync(string userPhone, string tokenPurpose)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expiration = DateTime.UtcNow.AddHours(1);

            _logger.LogInformation($"Generating token for userPhone: {userPhone}, tokenPurpose: {tokenPurpose}, token: {token}, expiration: {expiration}");

            var userToken = new UserRecoveryTokens
            {
                UserPhone = userPhone,
                Token = token,
                Purpose = tokenPurpose,
                Expiration = expiration
            };

            _context.UserRecoveryTokens.Add(userToken);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task<bool> ValidateTokenAsync(string token, string tokenPurpose)
        {
            _logger.LogInformation($"Validating token: {token}, tokenPurpose: {tokenPurpose}");

            var userToken = await _context.UserRecoveryTokens.FirstOrDefaultAsync(t => t.Token == token && t.Purpose == tokenPurpose);

            if (userToken == null)
            {
                _logger.LogWarning($"Token not found or purpose mismatch: {token}, tokenPurpose: {tokenPurpose}");
                return false;
            }

            if (userToken.Expiration < DateTime.UtcNow)
            {
                _logger.LogWarning($"Token expired: {token}, expiration: {userToken.Expiration}");
                return false;
            }

            _logger.LogInformation($"Token validated successfully: {token}");
            return true;
        }

        public async Task RevokeTokenAsync(string token)
        {
            _logger.LogInformation($"Revoking token: {token}");

            var userToken = await _context.UserRecoveryTokens.FirstOrDefaultAsync(t => t.Token == token);

            if (userToken != null)
            {
                _context.UserRecoveryTokens.Remove(userToken);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Token revoked: {token}");
            }
            else
            {
                _logger.LogWarning($"Token not found for revocation: {token}");
            }
        }
    }
}
