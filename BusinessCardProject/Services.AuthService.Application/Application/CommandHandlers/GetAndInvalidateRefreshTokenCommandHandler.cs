using DTOs.DTO.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetAndInvalidateRefreshTokenCommandHandler
        : IRequestHandler<GetAndInvalidateRefreshTokenCommand, RefreshTokenInfo?>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;

        public GetAndInvalidateRefreshTokenCommandHandler(IAuthDbContext context, IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<RefreshTokenInfo?> Handle(GetAndInvalidateRefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken)) return null;

            var tokenHash = await _mediator.Send(new HashRefreshTokenQuery(request.RefreshToken), cancellationToken);
            var refreshToken = await _context.RefreshToken
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash,
                    cancellationToken: cancellationToken);

            if (refreshToken == null || refreshToken.IsRevoked ||
                refreshToken.ExpiresAtUtc < SystemClock.Instance.GetCurrentInstant())
            {
                return null;
            }

            refreshToken.ChangeIsRevoked(true);
            _context.RefreshToken.Update(refreshToken);

            return new RefreshTokenInfo(
                UserId: refreshToken.UserId.ToString(),
                ExpiresAt: refreshToken.ExpiresAtUtc,
                IsRevoked: true
            );
        }
    }
}