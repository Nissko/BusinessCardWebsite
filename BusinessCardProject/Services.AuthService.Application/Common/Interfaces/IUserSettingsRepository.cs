using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IUserSettingsRepository
    {
        /// <summary>
        /// 
        /// </summary>
        Task<UserSettingEntity?> GetByUserId(GetUserSettingsByUserIdQuery query);

        /// <summary>
        /// 
        /// </summary>
        Task Save(SaveUserSettingsCommand command);
    }
}