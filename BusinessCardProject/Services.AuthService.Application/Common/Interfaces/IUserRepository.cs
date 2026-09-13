using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using RequestModels.User;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Common.Interfaces
{
    public interface IUserRepository
    {
        /// <summary>
        /// Создание пользователя
        /// </summary>
        Task<bool> CreateUser(CreateUserRequest request);

        /// <summary>
        /// Изменение пользовательских данных
        /// </summary>
        Task<bool> UpdateUser(UpdateUserRequest request);

        /// <summary>
        /// Изменение аватара пользователя
        /// </summary>
        Task<bool> UpdateUserAvatar(UpdateUserAvatarCommand command);

        /// <summary>
        /// Получение пользователя
        /// </summary>
        Task<UserDto> GetUser(GetUserQuery query);

        /// <summary>
        /// Поиск пользователя по почте
        /// </summary>
        Task<UserDto> GetUserByEmail(GetUserByEmailQuery query);

        /// <summary>
        /// Проверка пароля
        /// </summary>
        /// <returns></returns>
        Task<bool> VerifyPassword(VerifyPasswordQuery query);

        /// <summary>
        /// Проверка верификации аккаунта
        /// </summary>
        Task<bool> CheckVerificationAcc(CheckVerificationAccountQuery query);

        /// <summary>
        /// Список ролей пользователя
        /// </summary>
        Task<List<string>> GetRoles(GetRolesQuery query);

        /// <summary>
        /// Добавление роли автора из ядра
        /// </summary>
        Task<bool> AddAuthorRole(AddAuthorRoleCommand command);

        /// <summary>
        /// Получение всех пользователей для админки
        /// </summary>
        Task<PaginationDto<UserDto>> GetUsersFromSearch(GetUsersSearchRequest request);

        /// <summary>
        /// Изменение пароля
        /// </summary>
        Task<bool> UpdatePassword(UpdateUserPasswordCommand command);
    }
}