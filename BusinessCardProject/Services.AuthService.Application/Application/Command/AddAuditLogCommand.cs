using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class AddAuditLogCommand : IRequest<Unit>, IWriteCommand<Unit>
    {
        public AddAuditLogCommand(Guid userId, string action, string? details, string? ipAddress, string? userAgent)
        {
            UserId = userId;
            Action = action;
            Details = details;
            IpAddress = ipAddress;
            UserAgent = userAgent;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string Action { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Details { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? IpAddress { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? UserAgent { get; private set; }
    }
}