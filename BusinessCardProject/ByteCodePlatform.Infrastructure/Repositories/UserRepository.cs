using ByteCodePlatform.Application.Application.Repositories.Commands.Users;
using ByteCodePlatform.Application.Application.Repositories.Queries.Users;
using ByteCodePlatform.Application.Common.Interfaces.Repositories;
using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;
using RequestModels.User;

namespace ByteCodePlatform.Infrastructure.Repositories
{
    public class UserRepository(IMediator mediator) : IUserRepository
    {
        private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

        public async Task<bool> CreateUser(Guid userId)
        {
            var addUser = await _mediator.Send(new AddUserCommand(userId));
            if (!addUser) throw new Exception("Произошла ошибка при добавлении нового пользователя");

            return addUser;
        }

        public async Task<UserAuthorDto> CreateAuthorUser(CreateAuthorRequest request)
        {
            var createAuthor = await _mediator.Send(new AddAuthorCommand(request.UserId)) ??
                               throw new Exception("Произошла ошибка при добавлении нового автора");

            return createAuthor;
        }

        public async Task<PaginationDto<UserDto>> GetUsersFromSearch(GetUsersSearchRequest request)
        {
            return await _mediator.Send(new SearchUsersQuery(request.Page, request.PageSize, request.Search,
                request.SortBy, request.SortDirection));
        }

        public async Task<bool> UpdateAuthorAvatar(UpdateAuthorAvatarCommand request)
        {
            var updateUserAvatar = await _mediator.Send(request);
            if (!updateUserAvatar) throw new Exception("Произошла ошибка при обновлении аватара автора");

            return await _mediator.Send(request);
        }
    }
}