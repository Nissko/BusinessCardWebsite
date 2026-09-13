using MediatR;
using NodaTime;

namespace Services.AuthService.Application.Application.Query;

public class FailedLoginGetConsecutiveFailuresQuery : IRequest<int>
{
    public FailedLoginGetConsecutiveFailuresQuery(Guid userId, Instant windowStart)
    {
        UserId = userId;
        WindowStart = windowStart;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public Instant WindowStart { get; private set; }
}