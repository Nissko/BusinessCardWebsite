using MediatR;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class AddAuditLogCommandHandler : IRequestHandler<AddAuditLogCommand, Unit>
    {
        private readonly IAuthDbContext _context;

        public AddAuditLogCommandHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<Unit> Handle(AddAuditLogCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var log = new AuditLogEntity(request.UserId, request.Action, request.Details, request.IpAddress,
                    request.UserAgent);

                _context.AuditLogs.Add(log);

                return Task.FromResult(Unit.Value);
            }
            catch (Exception exception)
            {
                return Task.FromException<Unit>(exception);
            }
        }
    }
}