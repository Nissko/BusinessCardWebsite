using DTOs.DTO.Auth;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetActiveRefreshTokenSessionsQuery : IRequest<IReadOnlyList<SessionInfo>>
    {
        public GetActiveRefreshTokenSessionsQuery(string accessToken, int limit)
        {
            AccessToken = accessToken;
            Limit = limit;
        }

        /// <summary>
        /// 
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int Limit { get; private set; }
    }
}