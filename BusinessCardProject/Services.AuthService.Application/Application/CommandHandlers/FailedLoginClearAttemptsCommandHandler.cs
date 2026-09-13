using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class FailedLoginClearAttemptsCommandHandler : IRequestHandler<FailedLoginClearAttemptsCommand, Unit>
{
    private readonly IAuthDbContext _context;

    public FailedLoginClearAttemptsCommandHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Unit> Handle(FailedLoginClearAttemptsCommand request, CancellationToken cancellationToken)
    {
        var attempts = await _context.FailedLoginAttempts
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken: cancellationToken);

        _context.FailedLoginAttempts.RemoveRange(attempts);

        return Unit.Value;
    }
}