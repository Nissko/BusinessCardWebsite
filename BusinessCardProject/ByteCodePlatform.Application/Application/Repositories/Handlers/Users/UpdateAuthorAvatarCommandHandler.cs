using ByteCodePlatform.Application.Application.Repositories.Commands.Users;
using ByteCodePlatform.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Users
{
    public class UpdateAuthorAvatarCommandHandler : IRequestHandler<UpdateAuthorAvatarCommand, bool>
    {
        private readonly IByteCodeCoreDbContext _context;

        public UpdateAuthorAvatarCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(UpdateAuthorAvatarCommand request, CancellationToken cancellationToken)
        {
            var author = await _context.Author.FirstOrDefaultAsync(au => au.UserId == request.UserId,
                cancellationToken: cancellationToken) ?? throw new Exception("Автор не найден");

            author.UpdateAuthorAvatar(request.AvatarId);
            _context.Author.Update(author);

            return true;
        }
    }
}