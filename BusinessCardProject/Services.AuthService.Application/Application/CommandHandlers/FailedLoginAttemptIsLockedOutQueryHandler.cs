using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NodaTime;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class FailedLoginAttemptIsLockedOutQueryHandler : IRequestHandler<FailedLoginAttemptIsLockedOutQuery, bool>
{
    private readonly IAuthDbContext _context;

    private readonly int _maxAttempts;
    private readonly TimeSpan _lockoutDuration;

    public FailedLoginAttemptIsLockedOutQueryHandler(IAuthDbContext context, IConfiguration configuration)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _maxAttempts = configuration.GetValue("AuthSettings:MaxFailedAttempts", 5);
        _lockoutDuration = TimeSpan.FromMinutes(configuration.GetValue<double>("AuthSettings:LockoutMinutes", 15));
    }

    public async Task<bool> Handle(FailedLoginAttemptIsLockedOutQuery request, CancellationToken cancellationToken)
    {
        var now = SystemClock.Instance.GetCurrentInstant();
        var lockoutStart = now.Minus(Duration.FromTicks(_lockoutDuration.Ticks));

        var count = await _context.FailedLoginAttempts
            .CountAsync(x => x.UserId == request.UserId
                             && x.AttemptedAt >= lockoutStart,
                cancellationToken: cancellationToken);

        return count >= _maxAttempts;
    }
}