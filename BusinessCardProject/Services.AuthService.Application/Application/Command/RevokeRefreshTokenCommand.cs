using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class RevokeRefreshTokenCommand : IRequest<Unit>, IWriteCommand<Unit>
    {
        public RevokeRefreshTokenCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RefreshToken { get; private set; }
    }
}