using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class RevokeAllRefreshTokensForUserCommand : IRequest<Unit>, IWriteCommand<Unit>
    {
        public RevokeAllRefreshTokensForUserCommand(string userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserId { get; private set; }
    }
}