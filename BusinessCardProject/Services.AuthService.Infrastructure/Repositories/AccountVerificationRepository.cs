using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class AccountVerificationRepository : IAccountVerificationRepository
    {
        private readonly IMediator _mediator;

        public AccountVerificationRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<bool> CreateRecord(CreateAccountVerificationRecordCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<bool> VerificationRecord(VerificationRecordCommand command)
        {
            return await _mediator.Send(command);
        }

        /// <summary>
        /// TODO: добавить расширенный вывод (Дата истечения, чтобы сделать красивый UI)
        /// TODO: (2) Переделать под транзакции
        /// </summary>
        public async Task<bool> CheckVerification(Guid userId)
        {
            //return (await _context.User.FindAsync([userId]))!.VerifyMail;
            return true;
        }
    }
}