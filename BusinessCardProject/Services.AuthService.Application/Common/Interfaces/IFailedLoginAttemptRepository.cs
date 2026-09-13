using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IFailedLoginAttemptRepository
    {
        /// <summary>
        /// Добавление записи об неудачной попытке входа
        /// </summary>
        Task RecordAttempt(FailedLoginAttemptRecordAttemptCommand command);

        /// <summary>
        /// Проверяет на блокировку пользователя
        /// </summary>
        Task<bool> IsLockedOut(FailedLoginAttemptIsLockedOutQuery query);

        /// <summary>
        /// Очистка истории
        /// </summary>
        Task ClearAttempts(FailedLoginClearAttemptsCommand command);

        /// <summary>
        /// Возврат кол-ва неудачных последовательных попыток 
        /// </summary>
        Task<int> GetConsecutiveFailures(FailedLoginGetConsecutiveFailuresQuery query);
    }
}