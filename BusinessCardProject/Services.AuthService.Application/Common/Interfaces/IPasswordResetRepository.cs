using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IPasswordResetRepository
    {
        /// <summary>
        /// Создание новой запись для сброса пароля
        /// </summary>
        Task<string> CreateRecord(CreatePasswordResetRecordCommand command);

        /// <summary>
        /// Получение действительной записи сброса пароля
        /// </summary>
        Task<PasswordResetEntity?> GetValidRecord(GetPasswordResetValidRecordQuery query);

        /// <summary>
        /// Для пометки, что запись была использована
        /// </summary>
        Task MarkAsUsed(PasswordResetRecordMarkAsUsedCommand command);

        /// <summary>
        /// Удаление всех записей с таблицы
        /// </summary>
        Task RevokeAllForUser(PasswordResetRevokeAllForUserCommand command);
    }
}