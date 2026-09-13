using DTOs.DTO.User;
using MediatR;
using NodaTime;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Users
{
    public class AddAuthorCommand : IRequest<UserAuthorDto>, IWriteCommand<UserAuthorDto>
    {
        public AddAuthorCommand(Guid userId)
        {
            UserId = userId;
            CreatedAt = SystemClock.Instance.GetCurrentInstant();
        }

        /// <summary>
        /// Ид пользователя
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Дата создания
        /// </summary>
        public Instant CreatedAt { get; private set; }
    }
}