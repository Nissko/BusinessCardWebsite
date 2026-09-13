using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers;

public class GetPasswordResetValidRecordQueryHandler : IRequestHandler<GetPasswordResetValidRecordQuery, PasswordResetEntity?>
{
    private readonly IAuthDbContext _context;

    public GetPasswordResetValidRecordQueryHandler(IAuthDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PasswordResetEntity?> Handle(GetPasswordResetValidRecordQuery request, CancellationToken cancellationToken)
    {
        var now = SystemClock.Instance.GetCurrentInstant();
        return await _context.PasswordResets
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                    r.UserId == request.UserId
                    && r.ResetToken == request.Token
                    && !r.IsUsed
                    && r.ExpiresAt > now,
                cancellationToken: cancellationToken);
    }
}