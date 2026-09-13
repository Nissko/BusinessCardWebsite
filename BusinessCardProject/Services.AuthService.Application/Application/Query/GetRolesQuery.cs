using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetRolesQuery : IRequest<List<string>>
    {
        public GetRolesQuery(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}