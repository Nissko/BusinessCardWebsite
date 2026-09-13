using MediatR;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class VerificationRecordCommandHandler : IRequestHandler<VerificationRecordCommand, bool>
    {
        private readonly IAuthDbContext _context;

        public VerificationRecordCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(VerificationRecordCommand request, CancellationToken cancellationToken)
        {
            var dateTimeNow = SystemClock.Instance.GetCurrentInstant();
            var dateTimeUtc = dateTimeNow.ToDateTimeUtc();
            var user = await _context.User.FindAsync([request.UserId], cancellationToken) ??
                       throw new Exception("Пользователь не найден");
            var verificationRecord = user.UserVerifications.FirstOrDefault()
                                     ?? throw new Exception("Запись верификации не найдена");

            if (user.VerifyMail) throw new Exception("Учетная запись уже подтверждена");
            if (dateTimeUtc > verificationRecord.ExpiresAt.ToDateTimeUtc() ||
                !verificationRecord.VerificationToken.Equals(request.VerificationCode))
            {
                throw new Exception("Запись верификации устарела");
            }

            verificationRecord.SetVerificationAt(dateTimeNow);
            user.SetVerified();

            _context.AccountVerification.Update(verificationRecord);
            _context.User.Update(user);

            return true;
        }
    }
}