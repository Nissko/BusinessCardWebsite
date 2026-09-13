using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class FailedLoginGetConsecutiveFailuresQueryHandler
    : IRequestHandler<FailedLoginGetConsecutiveFailuresQuery, int>
{
    private readonly IAuthDbContext _context;

    public FailedLoginGetConsecutiveFailuresQueryHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<int> Handle(FailedLoginGetConsecutiveFailuresQuery request, CancellationToken cancellationToken)
    {
        return await _context.FailedLoginAttempts
            .CountAsync(x => x.UserId == request.UserId
                             && x.AttemptedAt >= request.WindowStart,
                cancellationToken: cancellationToken);
    }
}