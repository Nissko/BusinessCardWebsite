using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class HashRefreshTokenQuery : IRequest<string>
    {
        public HashRefreshTokenQuery(string token)
        {
            Token = token;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token { get; private set; }
    }
}