using MediatR;
using Microsoft.Extensions.Configuration;
using RequestModels.Email;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Application.Common.Interfaces.GrpcClients;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class SendPasswordResetQueryHandler : IRequestHandler<SendPasswordResetQuery, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordResetRepository _passwordResetRepo;
        private readonly IMailServiceGrpcServiceClient _mailService;
        private readonly IConfiguration _configuration;

        public SendPasswordResetQueryHandler(
            IUserRepository userRepository,
            IPasswordResetRepository passwordResetRepo,
            IMailServiceGrpcServiceClient mailService,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _passwordResetRepo = passwordResetRepo;
            _mailService = mailService;
            _configuration = configuration;
        }

        public async Task<bool> Handle(SendPasswordResetQuery request, CancellationToken cancellationToken)
        {
            var userDto = await _userRepository.GetUserByEmail(new GetUserByEmailQuery(request.Email));
            var userId = userDto.Id;

            var resetToken = await _passwordResetRepo.CreateRecord(new CreatePasswordResetRecordCommand(userId));

            var clientUrl = _configuration.GetValue<string>("FrontendLink:Url") 
                            ?? "https://it-bytecode.splinterkeenetic.netcraze.club";
            var resetLink = $"{clientUrl}/reset-password/{userId}/{resetToken}";

            await _mailService.SendEmailMessageAsync(new EmailMessageRequest(
                To: [request.Email],
                Cc: [],
                Bcc: [],
                From: _configuration["MailSettings:From"]!,
                DisplayName: _configuration["MailSettings:DisplayName"]!,
                ReplyTo: "",
                ReplyToName: "",
                Subject: "Сброс пароля",
                Body: resetLink,
                IsHtml: false,
                TemplateName: ""
            ));

            return true;
        }
    }
}