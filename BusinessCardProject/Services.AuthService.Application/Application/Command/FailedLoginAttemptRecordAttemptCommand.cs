using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command;

public class FailedLoginAttemptRecordAttemptCommand : IRequest<Unit>, IWriteCommand<Unit>
{
    public FailedLoginAttemptRecordAttemptCommand(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>
    /// 
    /// </summary>
    public  Guid UserId { get; private set; }
}