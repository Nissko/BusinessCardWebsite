using DTOs.DTO.Auth;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IAuditLogRepository
    {
        /// <summary>
        /// 
        /// </summary>
        Task Log(AddAuditLogCommand command);

        /// <summary>
        /// 
        /// </summary>
        Task<IReadOnlyList<AuditLogDto>> GetLogsForUser(GetAuditLogsForUserQuery query);
    }
}