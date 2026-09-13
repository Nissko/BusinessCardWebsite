using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class CreatePasswordResetRecordCommand : IRequest<string>, IWriteCommand<string>
    {
        public CreatePasswordResetRecordCommand(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}