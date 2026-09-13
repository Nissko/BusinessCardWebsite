using MediatR;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUserSettingsByUserIdQuery : IRequest<UserSettingEntity?>
    {
        public GetUserSettingsByUserIdQuery(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private  set; }
    }
}