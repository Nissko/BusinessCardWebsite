using MediatR;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Users
{
    /// <summary>
    /// Команда на добавление нового пользователя
    /// </summary>
    public class AddUserCommand(Guid userId) : IRequest<bool>, IWriteCommand<bool>
    {
        public Guid UserId { get; private set; } = userId;
    }
}