using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class UpdateUserAvatarCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public UpdateUserAvatarCommand(Guid userId, string avatarId)
        {
            UserId = userId;
            AvatarId = avatarId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string AvatarId { get; private set; }
    }
}