using DTOs.DTO.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetAuditLogsForUserQueryHandler : IRequestHandler<GetAuditLogsForUserQuery, IReadOnlyList<AuditLogDto>>
    {
        private readonly IAuthDbContext _context;

        public GetAuditLogsForUserQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IReadOnlyList<AuditLogDto>> Handle(GetAuditLogsForUserQuery request,
            CancellationToken cancellationToken)
        {
            var skip = (request.Page - 1) * request.PageSize;
            return await _context.AuditLogs
                .Where(l => l.UserId == request.UserId)
                .OrderByDescending(l => l.CreatedAt)
                .Skip(skip)
                .Take(request.PageSize)
                .Select(l => new AuditLogDto(
                    l.UserId, l.Action, l.Details, l.CreatedAt, l.IpAddress, l.UserAgent))
                .ToListAsync(cancellationToken: cancellationToken);
        }
    }
}