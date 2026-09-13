using DTOs.DTO.User;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class TokenGenerateAccessTokenQuery(UserDto user) : IRequest<string>
    {
        public UserDto User { get; private set; } = user;
    }
}