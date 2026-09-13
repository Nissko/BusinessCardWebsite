using System.Security.Cryptography;
using System.Text;
using MediatR;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class HashRefreshTokenQueryHandler : IRequestHandler<HashRefreshTokenQuery, string>
    {
        public Task<string> Handle(HashRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Token))
                {
                    throw new ArgumentException("Token cannot be empty", nameof(request.Token));
                }

                var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.Token));

                return Task.FromResult(Convert.ToBase64String(hashBytes));
            }
            catch (Exception exception)
            {
                return Task.FromException<string>(exception);
            }
        }
    }
}