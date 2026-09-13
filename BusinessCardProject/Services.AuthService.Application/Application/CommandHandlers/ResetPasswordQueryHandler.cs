using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class ResetPasswordQueryHandler : IRequestHandler<ResetPasswordQuery, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordResetRepository _passwordResetRepo;

        public ResetPasswordQueryHandler(IUserRepository userRepository, IPasswordResetRepository passwordResetRepo)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordResetRepo = passwordResetRepo ?? throw new ArgumentNullException(nameof(passwordResetRepo));
        }

        public async Task<bool> Handle(ResetPasswordQuery request, CancellationToken cancellationToken)
        {
            var record = await _passwordResetRepo.GetValidRecord(
                new GetPasswordResetValidRecordQuery(request.UserId, request.ResetToken));
            if (record == null) throw new Exception("Токен сброса пароля недействителен или истек");

            var user = await _userRepository.GetUser(new GetUserQuery(request.UserId));

            await _userRepository.UpdatePassword(new UpdateUserPasswordCommand(user.Id, request.NewPassword));

            await _passwordResetRepo.MarkAsUsed(new PasswordResetRecordMarkAsUsedCommand
                (request.UserId, request.ResetToken));
            await _passwordResetRepo.RevokeAllForUser(new PasswordResetRevokeAllForUserCommand(request.UserId));

            return true;
        }
    }
}