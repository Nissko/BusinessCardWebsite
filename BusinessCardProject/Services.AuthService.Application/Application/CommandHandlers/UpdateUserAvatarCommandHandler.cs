using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class UpdateUserAvatarCommandHandler : IRequestHandler<UpdateUserAvatarCommand, bool>
    {
        private readonly IAuthDbContext _context;

        public UpdateUserAvatarCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(UpdateUserAvatarCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync(request.UserId, cancellationToken) ??
                       throw new Exception("Пользователь не найден");
        
            user.UpdateAvatar(request.AvatarId);

            _context.User.Update(user);

            return true;
        }
    }
}