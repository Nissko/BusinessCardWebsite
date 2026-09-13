using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUserIdFromAccessTokenQuery : IRequest<Guid>
    {
        public GetUserIdFromAccessTokenQuery(string accessToken)
        {
            AccessToken = accessToken;
        }

        /// <summary>
        /// 
        /// </summary>
        public string AccessToken { get; private set; }
    }
}