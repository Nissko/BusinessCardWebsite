using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class PasswordResetRevokeAllForUserCommandHandler : IRequestHandler<PasswordResetRevokeAllForUserCommand, Unit>
{
    private readonly IAuthDbContext _context;

    public PasswordResetRevokeAllForUserCommandHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Unit> Handle(PasswordResetRevokeAllForUserCommand request, CancellationToken cancellationToken)
    {
        var records = await _context.PasswordResets
            .Where(r => r.UserId == request.UserId && !r.IsUsed)
            .ToListAsync(cancellationToken: cancellationToken);

        _context.PasswordResets.RemoveRange(records);

        return Unit.Value;
    }
}