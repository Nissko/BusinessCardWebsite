using MediatR;
using NodaTime;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class SaveRefreshTokenCommand : IRequest<Unit>, IWriteCommand<Unit>
    {
        public SaveRefreshTokenCommand(string refreshToken, string userId, Instant expiresAt, string? userAgent)
        {
            RefreshToken = refreshToken;
            UserId = userId;
            ExpiresAt = expiresAt;
            UserAgent = userAgent;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RefreshToken { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string UserId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public Instant ExpiresAt { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? UserAgent { get; private set; }
    }
}