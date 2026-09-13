using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class CreatePasswordResetRecordCommandHandler : IRequestHandler<CreatePasswordResetRecordCommand, string>
{
    private readonly IAuthDbContext _context;

    public CreatePasswordResetRecordCommandHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<string> Handle(CreatePasswordResetRecordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.User.FindAsync([request.UserId], cancellationToken)
                   ?? throw new Exception("Пользователь не найден");

        var existing = await _context.PasswordResets
            .Where(r => r.UserId == user.Id && !r.IsUsed && r.ExpiresAt > SystemClock.Instance.GetCurrentInstant())
            .ToListAsync(cancellationToken: cancellationToken);

        if (existing.Count != 0)
        {
            _context.PasswordResets.RemoveRange(existing);
        }

        var token = Guid.NewGuid().ToString("N");
        var record = new PasswordResetEntity(user.Id, token);

        _context.PasswordResets.Add(record);

        return record.ResetToken;
    }
}