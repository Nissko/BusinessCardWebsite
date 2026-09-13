using System.IdentityModel.Tokens.Jwt;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUserIdFromAccessTokenQueryHandler : IRequestHandler<GetUserIdFromAccessTokenQuery, Guid>
    {
        private readonly IAuthDbContext _context;

        public GetUserIdFromAccessTokenQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Guid> Handle(GetUserIdFromAccessTokenQuery request, CancellationToken cancellationToken)
        {
            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(request.AccessToken))
            {
                throw new Exception("Не удалось считать токен");
            }

            var jwt = handler.ReadJwtToken(request.AccessToken);
            var userName = jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
            var user = await _context.User.FirstOrDefaultAsync(x => x.NickName == userName,
                           cancellationToken: cancellationToken)
                       ?? throw new Exception("Пользователь не найден");

            return user.Id;
        }
    }
}