using System.Security.Cryptography;
using MediatR;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class TokenGenerateRefreshTokenQueryHandler : IRequestHandler<TokenGenerateRefreshTokenQuery, string>
    {
        public Task<string> Handle(TokenGenerateRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var randomBytes = new byte[64];
                using var rng = RandomNumberGenerator.Create();
                rng.GetBytes(randomBytes);
                return Task.FromResult(Convert.ToBase64String(randomBytes));
            }
            catch (Exception exception)
            {
                return Task.FromException<string>(exception);
            }
        }
    }
}