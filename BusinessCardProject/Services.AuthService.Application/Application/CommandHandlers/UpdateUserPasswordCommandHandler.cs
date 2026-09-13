using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class UpdateUserPasswordCommandHandler : IRequestHandler<UpdateUserPasswordCommand, bool>
    {
        private readonly IAuthDbContext _context;

        public UpdateUserPasswordCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(UpdateUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken) ??
                       throw new("Пользователь не найден");

            user.UpdatePassword(BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12));

            _context.User.Update(user);

            return true;
        }
    }
}