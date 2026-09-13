using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class FailedLoginAttemptRepository : IFailedLoginAttemptRepository
    {
        private readonly IMediator _mediator;


        public FailedLoginAttemptRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task RecordAttempt(FailedLoginAttemptRecordAttemptCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task<bool> IsLockedOut(FailedLoginAttemptIsLockedOutQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task ClearAttempts(FailedLoginClearAttemptsCommand command)
        {
            _ = await _mediator.Send(command);
        }

        public async Task<int> GetConsecutiveFailures(FailedLoginGetConsecutiveFailuresQuery query)
        {
            return await _mediator.Send(query);
        }
    }
}