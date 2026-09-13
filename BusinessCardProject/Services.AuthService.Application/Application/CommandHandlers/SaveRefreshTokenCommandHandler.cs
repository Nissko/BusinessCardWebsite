using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class SaveRefreshTokenCommandHandler : IRequestHandler<SaveRefreshTokenCommand, Unit>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;

        public SaveRefreshTokenCommandHandler(IAuthDbContext context, IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<Unit> Handle(SaveRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new ArgumentException("Refresh token cannot be empty", nameof(request.RefreshToken));
            if (string.IsNullOrWhiteSpace(request.UserId))
                throw new ArgumentException("User ID cannot be empty", nameof(request.UserId));
            if (request.ExpiresAt <= SystemClock.Instance.GetCurrentInstant())
                throw new ArgumentException("Expiration date must be in the future", nameof(request.ExpiresAt));

            var userIdGuid = Guid.Parse(request.UserId);
            if (!string.IsNullOrWhiteSpace(request.UserAgent))
            {
                // Ищем токены по UserAgent, если находим, то отменяем и создаем новый
                var oldDeviceToken = await _context.RefreshToken
                    .FirstOrDefaultAsync(x => x.UserId == userIdGuid 
                                              && x.UserAgent == request.UserAgent 
                                              && !x.IsRevoked 
                                              && x.ExpiresAtUtc > SystemClock.Instance.GetCurrentInstant(), cancellationToken: cancellationToken);
                
                if (oldDeviceToken != null)
                {
                    oldDeviceToken.ChangeIsRevoked(true);
                    _context.RefreshToken.Update(oldDeviceToken);
                }
            }
        
            var tokenHash = await _mediator.Send(new HashRefreshTokenQuery(request.RefreshToken), cancellationToken);
            var newRefreshToken = new RefreshTokenEntity(
                tokenHash: tokenHash,
                userId: userIdGuid,
                createdAtUtc: SystemClock.Instance.GetCurrentInstant(),
                expiresAtUtc: request.ExpiresAt,
                isRevoked: false,
                userAgent: request.UserAgent
            );
            
            await _context.RefreshToken.AddAsync(newRefreshToken, cancellationToken);

            return Unit.Value;
        }
    }
}