using GlobalEnums.EmailNotifications;
using MediatR;
using Microsoft.Extensions.Configuration;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class
        CreateAccountVerificationRecordCommandHandler : IRequestHandler<CreateAccountVerificationRecordCommand, bool>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;
        private readonly string _clientUrl;
        private const string EmailSubject = "Подтверждение аккаунта";
        private readonly List<string> _emailRecipients = [];

        public CreateAccountVerificationRecordCommandHandler(IAuthDbContext context, IMediator mediator,
            IConfiguration configuration)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            var configurationSetting = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _clientUrl = configurationSetting.GetValue<string>("FrontendLink:Url") ??
                         "https://it-bytecode.splinterkeenetic.netcraze.club";
        }

        public async Task<bool> Handle(CreateAccountVerificationRecordCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken)
                       ?? throw new Exception("Пользователь не найден");
            if (user.VerifyMail) throw new Exception("Учетная запись уже подтверждена");
            if (user.UserVerifications.Count != 0)
            {
                var verificationRecord = user.UserVerifications.FirstOrDefault();
                if (verificationRecord != null) _context.AccountVerification.Remove(verificationRecord);
            }

            var record = await _mediator.Send(new CreateNewVerificationRecordEntityCommand(request.UserId),
                cancellationToken);

            //Отправка сообщения на почту
            _emailRecipients.Add(user.Email);
            await _mediator.Send(new SendMailNotificationQuery(subject: EmailSubject,
                body: $"{_clientUrl}/verification-account/{record.UserId}/{record.VerificationToken}",
                to: _emailRecipients,
                templateName: nameof(EmailTemplatesEnum.VerificationAccountTemplate)), cancellationToken);

            return true;
        }
    }
}