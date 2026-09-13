using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class VerificationRecordCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public VerificationRecordCommand(Guid userId, string verificationCode)
        {
            UserId = userId;
            VerificationCode = verificationCode;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string VerificationCode { get; private set; }
    }
}