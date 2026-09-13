using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class CreateAccountVerificationRecordCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public CreateAccountVerificationRecordCommand(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}