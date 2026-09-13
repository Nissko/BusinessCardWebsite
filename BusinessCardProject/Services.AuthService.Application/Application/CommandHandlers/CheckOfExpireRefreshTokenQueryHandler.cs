using DTOs.DTO.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class CheckOfExpireRefreshTokenQueryHandler : IRequestHandler<CheckOfExpireRefreshTokenQuery, RefreshTokenInfo?>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;

        public CheckOfExpireRefreshTokenQueryHandler(IAuthDbContext context, IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<RefreshTokenInfo?> Handle(CheckOfExpireRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken)) return null;

            var tokenHash = await _mediator.Send(new HashRefreshTokenQuery(request.RefreshToken), cancellationToken);;
            var refreshTokenEntity = await _context.RefreshToken
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken: cancellationToken);

            if (refreshTokenEntity == null || refreshTokenEntity.IsRevoked ||
                refreshTokenEntity.ExpiresAtUtc < SystemClock.Instance.GetCurrentInstant())
            {
                return null;
            }

            return new RefreshTokenInfo(
                UserId: refreshTokenEntity.UserId.ToString(),
                ExpiresAt: refreshTokenEntity.ExpiresAtUtc,
                IsRevoked: false
            );
        }
    }
}