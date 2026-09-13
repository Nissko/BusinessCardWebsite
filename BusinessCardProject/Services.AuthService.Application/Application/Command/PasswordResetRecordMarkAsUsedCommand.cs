using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command;

public class PasswordResetRecordMarkAsUsedCommand : IRequest<Unit>, IWriteCommand<Unit>
{
    public PasswordResetRecordMarkAsUsedCommand(Guid userId, string token)
    {
        UserId = userId;
        Token = token;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public string Token { get; private set; }
}