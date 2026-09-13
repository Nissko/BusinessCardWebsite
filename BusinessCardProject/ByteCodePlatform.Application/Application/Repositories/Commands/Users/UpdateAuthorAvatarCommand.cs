using MediatR;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Users
{
    public class UpdateAuthorAvatarCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public UpdateAuthorAvatarCommand(Guid userId, string avatarId)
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