using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class AddAuthorRoleCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public AddAuthorRoleCommand(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}