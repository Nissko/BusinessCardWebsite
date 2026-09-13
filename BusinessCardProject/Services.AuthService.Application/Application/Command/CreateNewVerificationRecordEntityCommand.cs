using MediatR;
using Services.AuthService.Domain.Entities;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class CreateNewVerificationRecordEntityCommand
        : IRequest<AccountActivationEntity>, IWriteCommand<AccountActivationEntity>
    {
        public CreateNewVerificationRecordEntityCommand(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}