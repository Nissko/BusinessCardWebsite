using DTOs.DTO.User;
using MediatR;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Extensions;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
    {
        private readonly IAuthDbContext _context;

        public GetUserQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FindAsync([request.UserId], cancellationToken) ??
                       throw new("Пользователь не найден");
            return user.GetUserDto();
        }
    }
}