using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command;

public class FailedLoginClearAttemptsCommand : IRequest<Unit>, IWriteCommand<Unit>
{
    public FailedLoginClearAttemptsCommand(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }
}