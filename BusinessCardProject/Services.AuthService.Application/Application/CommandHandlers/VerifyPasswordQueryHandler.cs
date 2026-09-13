using MediatR;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class VerifyPasswordQueryHandler : IRequestHandler<VerifyPasswordQuery, bool>
    {
        private readonly IAuthDbContext _context;

        public VerifyPasswordQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(VerifyPasswordQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken)
                       ?? throw new("Пользователь не найден");
            return BCrypt.Net.BCrypt.Verify(request.PlainPassword, user.PasswordHash);
        }
    }
}