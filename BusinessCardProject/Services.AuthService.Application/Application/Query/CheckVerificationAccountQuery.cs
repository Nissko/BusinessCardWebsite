using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class CheckVerificationAccountQuery : IRequest<bool>
    {
        public CheckVerificationAccountQuery(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
    }
}