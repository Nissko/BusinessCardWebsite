using DTOs.DTO.Auth;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class CheckOfExpireRefreshTokenQuery : IRequest<RefreshTokenInfo?>
    {
        public CheckOfExpireRefreshTokenQuery(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RefreshToken { get; private set; }
    }
}