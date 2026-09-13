using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command;

public class PasswordResetRevokeAllForUserCommand : IRequest<Unit>, IWriteCommand<Unit>
{
    public PasswordResetRevokeAllForUserCommand(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }
}