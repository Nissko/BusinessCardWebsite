using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;
using Services.AuthService.Domain.Enums;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class AddAuthorRoleCommandHandler : IRequestHandler<AddAuthorRoleCommand, bool>
    {
        private readonly IAuthDbContext _context;

        public AddAuthorRoleCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(AddAuthorRoleCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken) ??
                       throw new("Пользователь не найден");

            if (user.UserRoles.Any(x => x.RoleId == UserRoleEnum.Author.Id))
            {
                throw new("Пользователь уже является автором");
            }

            user.SetAuthor(true);
            var newRole = new UserRolesEntity(user.Id, UserRoleEnum.Author.Id);

            _context.UserRole.Add(newRole);
            _context.User.Update(user);

            return true;
        }
    }
}