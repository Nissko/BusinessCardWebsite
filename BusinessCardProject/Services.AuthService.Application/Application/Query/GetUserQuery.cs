using DTOs.DTO.User;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUserQuery : IRequest<UserDto>
    {
        public GetUserQuery(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public  Guid UserId { get; private set; }
    }
}