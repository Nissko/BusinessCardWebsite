using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class RevokeAllRefreshTokensForUserCommandHandler : IRequestHandler<RevokeAllRefreshTokensForUserCommand, Unit>
    {
        private readonly IAuthDbContext _context;

        public RevokeAllRefreshTokensForUserCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Unit> Handle(RevokeAllRefreshTokensForUserCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId)) return Unit.Value;

            var userGuid = Guid.Parse(request.UserId);
            await _context.RefreshToken
                .Where(t => t.UserId == userGuid && !t.IsRevoked)
                .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.IsRevoked, true)
                        .SetProperty(t => t.ExpiresAtUtc, SystemClock.Instance.GetCurrentInstant()),
                    cancellationToken: cancellationToken);
        
            return Unit.Value;
        }
    }
}