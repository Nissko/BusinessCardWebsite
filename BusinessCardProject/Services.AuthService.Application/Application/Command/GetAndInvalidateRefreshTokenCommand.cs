using DTOs.DTO.Auth;
using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class GetAndInvalidateRefreshTokenCommand : IRequest<RefreshTokenInfo?>, IWriteCommand<RefreshTokenInfo?>
    {
        public GetAndInvalidateRefreshTokenCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RefreshToken { get; private set; }
    }
}