using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class PasswordResetRecordMarkAsUsedCommandHandler : IRequestHandler<PasswordResetRecordMarkAsUsedCommand, Unit>
{
    private readonly IAuthDbContext _context;

    public PasswordResetRecordMarkAsUsedCommandHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Unit> Handle(PasswordResetRecordMarkAsUsedCommand request, CancellationToken cancellationToken)
    {
        var record = await _context.PasswordResets
            .FirstOrDefaultAsync(r => r.UserId == request.UserId
                                      && r.ResetToken == request.Token,
                cancellationToken: cancellationToken);

        record?.MarkAsUsed();
        if (record != null) _context.PasswordResets.Update(record);

        return Unit.Value;
    }
}