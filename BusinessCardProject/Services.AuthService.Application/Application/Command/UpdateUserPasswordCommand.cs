using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class UpdateUserPasswordCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public UpdateUserPasswordCommand(Guid userId, string newPassword)
        {
            UserId = userId;
            NewPassword = newPassword;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public string NewPassword { get; private set; }
    }
}