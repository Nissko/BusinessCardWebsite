using MediatR;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUserSettingsByUserIdQueryHandler : IRequestHandler<GetUserSettingsByUserIdQuery, UserSettingEntity?>
    {
        private readonly IAuthDbContext _context;

        public GetUserSettingsByUserIdQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserSettingEntity?> Handle(GetUserSettingsByUserIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.UserSettings.FindAsync([request.UserId], cancellationToken);
        }
    }
}