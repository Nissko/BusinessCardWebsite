using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class FailedLoginAttemptRecordAttemptCommandHandler
    : IRequestHandler<FailedLoginAttemptRecordAttemptCommand, Unit>
{
    private readonly IAuthDbContext _context;

    private readonly int _maxAttempts;
    private readonly TimeSpan _cleanupWindow;

    public FailedLoginAttemptRecordAttemptCommandHandler(IAuthDbContext context, IConfiguration configuration)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _maxAttempts = configuration.GetValue("AuthSettings:MaxFailedAttempts", 5);
        _cleanupWindow = TimeSpan.FromHours(configuration.GetValue<double>("AuthSettings:CleanupWindowHours", 24));
    }

    public async Task<Unit> Handle(FailedLoginAttemptRecordAttemptCommand request, CancellationToken cancellationToken)
    {
        var now = SystemClock.Instance.GetCurrentInstant();
        var windowStart = now.Minus(Duration.FromTicks(_cleanupWindow.Ticks));

        var oldAttempts = _context.FailedLoginAttempts
            .Where(x => x.UserId == request.UserId && x.AttemptedAt < windowStart);
        _context.FailedLoginAttempts.RemoveRange(oldAttempts);

        var recentCount = await _context.FailedLoginAttempts
            .CountAsync(x => x.UserId == request.UserId && x.AttemptedAt >= windowStart,
                cancellationToken: cancellationToken);

        if (recentCount < _maxAttempts)
        {
            _context.FailedLoginAttempts.Add(new FailedLoginAttemptEntity(request.UserId));
        }

        return Unit.Value;
    }
}