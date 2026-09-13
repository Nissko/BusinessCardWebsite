using DTOs.DTO.Auth;
using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshToken
    {
        private readonly IMediator _mediator;

        public RefreshTokenRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task Save(SaveRefreshTokenCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task<RefreshTokenInfo?> GetAndInvalidate(GetAndInvalidateRefreshTokenCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<RefreshTokenInfo?> CheckOfExpireRefreshToken(CheckOfExpireRefreshTokenQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task Revoke(RevokeRefreshTokenCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task RevokeAllForUser(RevokeAllRefreshTokensForUserCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task<IReadOnlyList<SessionInfo>> GetActiveSessions(GetActiveRefreshTokenSessionsQuery query)
        {
            return await _mediator.Send(query);
        }
    }
}