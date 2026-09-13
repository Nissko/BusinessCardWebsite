using Services.AuthService.Application.Application.Command;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IAccountVerificationRepository
    {
        /// <summary>
        /// Добавить новую запись
        /// </summary>
        Task<bool> CreateRecord(CreateAccountVerificationRecordCommand command);

        /// <summary>
        /// Подтверждение аккаунта
        /// </summary>
        Task<bool> VerificationRecord(VerificationRecordCommand command);
        
        /// <summary>
        /// Проверка прохождения верификации у пользователя. TODO: Для вызова на frontend-e
        /// </summary>
        Task<bool> CheckVerification(Guid userId);
    }
}