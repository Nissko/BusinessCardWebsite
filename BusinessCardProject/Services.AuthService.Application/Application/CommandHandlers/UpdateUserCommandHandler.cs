using MediatR;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        public IAuthDbContext _context;

        public UpdateUserCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            if (_context.User.Any(x => x.Email == request.UpdateUserRequest.Email))
                throw new("Электронная почта пользователя уже существует");
            if (_context.User.Any(x => x.NickName == request.UpdateUserRequest.NickName))
                throw new("Псевдоним пользователя уже существует");

            var user = await _context.User.FindAsync(request.UpdateUserRequest.Id, cancellationToken)
                       ?? throw new("Пользователь не найден");
            user.UpdateUser(request.UpdateUserRequest.Surname, request.UpdateUserRequest.Name,
                request.UpdateUserRequest.NickName, request.UpdateUserRequest.Email,
                SystemClock.Instance.GetCurrentInstant());

            _context.User.Update(user);

            return true;
        }
    }
}