using DTOs.DTO.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetActiveRefreshTokenSessionsQueryHandler
        : IRequestHandler<GetActiveRefreshTokenSessionsQuery, IReadOnlyList<SessionInfo>>
    {
        private readonly IAuthDbContext _context;
        private readonly IMediator _mediator;

        public GetActiveRefreshTokenSessionsQueryHandler(IAuthDbContext context, IMediator mediator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<IReadOnlyList<SessionInfo>> Handle(GetActiveRefreshTokenSessionsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = await _mediator.Send(new GetUserIdFromAccessTokenQuery(request.AccessToken), cancellationToken);
            var user = await _context.User.FindAsync([userId], cancellationToken)
                       ?? throw new Exception("Пользователь не найден");
            var dateTimeNow = SystemClock.Instance.GetCurrentInstant();

            return await _context.RefreshToken
                .AsNoTracking()
                .Where(t => t.UserId == user.Id && !t.IsRevoked && t.ExpiresAtUtc > dateTimeNow)
                .OrderByDescending(t => t.CreatedAtUtc)
                .Take(request.Limit)
                .Select(t => new SessionInfo(t.TokenHash, t.CreatedAtUtc, t.ExpiresAtUtc, t.UserAgent))
                .ToListAsync(cancellationToken: cancellationToken);
        }
    }
}