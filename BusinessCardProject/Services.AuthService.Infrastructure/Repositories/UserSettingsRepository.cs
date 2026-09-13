using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class UserSettingsRepository : IUserSettingsRepository
    {
        private readonly IMediator _mediator;

        public UserSettingsRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<UserSettingEntity?> GetByUserId(GetUserSettingsByUserIdQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task Save(SaveUserSettingsCommand command)
        {
            _ = await _mediator.Send(command);
        }
    }
}