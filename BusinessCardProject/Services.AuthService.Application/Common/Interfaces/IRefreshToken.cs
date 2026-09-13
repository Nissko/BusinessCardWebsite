using DTOs.DTO.Auth;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IRefreshToken
    {
        /// <summary>
        /// Сохранение нового refresh token для пользователя
        /// </summary>
        Task Save(SaveRefreshTokenCommand command);

        /// <summary>
        /// Получение информации о токене обновления и немедленное аннулирование.
        /// Используется для предотвращения повторного использования
        /// </summary>
        Task<RefreshTokenInfo?> GetAndInvalidate(GetAndInvalidateRefreshTokenCommand command);

        /// <summary>
        /// Проверка токена на истечение или принудительного отзыва
        /// </summary>
        Task<RefreshTokenInfo?> CheckOfExpireRefreshToken(CheckOfExpireRefreshTokenQuery query);

        /// <summary>
        /// Аннулирование определенного токена
        /// </summary>
        Task Revoke(RevokeRefreshTokenCommand command);

        /// <summary>
        /// Аннулирование всех активных токенов обновления для пользователя.
        /// Для logout all и при смене пароля
        /// </summary>
        Task RevokeAllForUser(RevokeAllRefreshTokensForUserCommand command);

        /// <summary>
        /// Получение списка активных сессий пользователя
        /// </summary>
        Task<IReadOnlyList<SessionInfo>> GetActiveSessions(GetActiveRefreshTokenSessionsQuery query);
    }
}