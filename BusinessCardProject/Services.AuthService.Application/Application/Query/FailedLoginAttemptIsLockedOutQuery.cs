using MediatR;

namespace Services.AuthService.Application.Application.Query;

public class FailedLoginAttemptIsLockedOutQuery : IRequest<bool>
{
    public FailedLoginAttemptIsLockedOutQuery(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }
}