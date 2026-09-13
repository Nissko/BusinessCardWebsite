using DTOs.DTO.User;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUserByEmailQuery : IRequest<UserDto>
    {
        public GetUserByEmailQuery(string email)
        {
            Email = email;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Email { get; private set; }
    }
}