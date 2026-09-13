using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class CreateNewVerificationRecordEntityCommandHandler : IRequestHandler<CreateNewVerificationRecordEntityCommand, AccountActivationEntity>
    {
        private readonly IAuthDbContext _context;

        public CreateNewVerificationRecordEntityCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<AccountActivationEntity> Handle(CreateNewVerificationRecordEntityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var token = Guid.NewGuid().ToString("N");
                var verificationRecord = new AccountActivationEntity(request.UserId, token);
            
                _context.AccountVerification.Add(verificationRecord);
            
                return Task.FromResult(verificationRecord);
            }
            catch (Exception exception)
            {
                return Task.FromException<AccountActivationEntity>(exception);
            }
        }
    }
}