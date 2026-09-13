using MediatR;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class CheckVerificationAccountQueryHandler : IRequestHandler<CheckVerificationAccountQuery, bool>
    {
        private readonly IAuthDbContext _context;

        public CheckVerificationAccountQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> Handle(CheckVerificationAccountQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken) ??
                       throw new Exception("Пользователь не найден");
            return user.VerifyMail;
        }
    }
}