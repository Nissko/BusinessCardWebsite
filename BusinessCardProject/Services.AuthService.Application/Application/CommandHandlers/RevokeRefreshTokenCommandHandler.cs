using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class RevokeRefreshTokenCommandHandler : IRequestHandler<RevokeRefreshTokenCommand, Unit>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;

        public RevokeRefreshTokenCommandHandler(IAuthDbContext context, IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<Unit> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken)) return Unit.Value;

            var tokenHash = await _mediator.Send(new HashRefreshTokenQuery(request.RefreshToken), cancellationToken);

            var refreshTokenDb = await _context.RefreshToken
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

            if (refreshTokenDb != null && !refreshTokenDb.IsRevoked)
            {
                refreshTokenDb.ChangeIsRevoked(true);
                _context.RefreshToken.Update(refreshTokenDb);
            }

            return Unit.Value;
        }
    }
}