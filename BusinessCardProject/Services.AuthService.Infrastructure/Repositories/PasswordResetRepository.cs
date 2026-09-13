using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class PasswordResetRepository : IPasswordResetRepository
    {
        private readonly IMediator _mediator;

        public PasswordResetRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<string> CreateRecord(CreatePasswordResetRecordCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<PasswordResetEntity?> GetValidRecord(GetPasswordResetValidRecordQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task MarkAsUsed(PasswordResetRecordMarkAsUsedCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task RevokeAllForUser(PasswordResetRevokeAllForUserCommand command)
        {
            _ = await _mediator.Send(command);
        }
    }
}