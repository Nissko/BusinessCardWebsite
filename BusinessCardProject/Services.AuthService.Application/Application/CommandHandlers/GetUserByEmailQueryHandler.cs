using DTOs.DTO.User;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Extensions;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, UserDto>
    {
        private readonly IAuthDbContext _context;

        public GetUserByEmailQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserDto> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FirstOrDefaultAsync(x => x.Email == request.Email,
                           cancellationToken: cancellationToken)
                       ?? throw new("Пользователь не найден");
            return user.GetUserDto();
        }
    }
}