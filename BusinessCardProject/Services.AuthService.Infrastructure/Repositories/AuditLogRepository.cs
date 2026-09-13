using DTOs.DTO.Auth;
using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly IMediator _mediator;

        public AuditLogRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task Log(AddAuditLogCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task<IReadOnlyList<AuditLogDto>> GetLogsForUser(GetAuditLogsForUserQuery query)
        {
            return await _mediator.Send(query);
        }
    }
}