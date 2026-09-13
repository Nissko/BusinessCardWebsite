using ByteCodePlatform.Application.Application.Repositories.Commands.Users;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Users
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, bool>
    {
        private readonly IByteCodeCoreDbContext _context;

        public AddUserCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<bool> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var newUser = new UserEntity(request.UserId);
                _context.User.Add(newUser);
                return Task.FromResult(true);
            }
            catch (Exception exception)
            {
                return Task.FromException<bool>(exception);
            }
        }
    }
}