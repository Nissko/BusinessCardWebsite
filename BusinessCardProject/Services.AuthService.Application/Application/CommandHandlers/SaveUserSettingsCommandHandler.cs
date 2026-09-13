using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class SaveUserSettingsCommandHandler : IRequestHandler<SaveUserSettingsCommand, Unit>
    {
        private readonly IAuthDbContext _context;

        public SaveUserSettingsCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Unit> Handle(SaveUserSettingsCommand request, CancellationToken cancellationToken)
        {
            var settings = await _context.UserSettings
                .FindAsync([request.UserId], cancellationToken);

            if (settings == null)
            {
                settings = new UserSettingEntity(request.UserId);
                _context.UserSettings.Add(settings);

                return Unit.Value;
            }

            settings.UpdateJsonSettings(request.JsonSettings);
            _context.UserSettings.Update(settings);

            return Unit.Value;
        }
    }
}