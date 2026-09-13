using DTOs.DTO.Auth;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetAuditLogsForUserQuery : IRequest<IReadOnlyList<AuditLogDto>>
    {
        public GetAuditLogsForUserQuery(Guid userId, int page, int pageSize)
        {
            UserId = userId;
            Page = page;
            PageSize = pageSize;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int Page { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; private set; }
    }
}