using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class VerifyPasswordQuery : IRequest<bool>
    {
        public VerifyPasswordQuery(Guid userId, string plainPassword)
        {
            UserId = userId;
            PlainPassword = plainPassword;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public string PlainPassword { get; private set; }
    }
}