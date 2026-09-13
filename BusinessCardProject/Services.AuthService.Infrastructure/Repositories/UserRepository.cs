using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;
using RequestModels.User;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMediator _mediator;

        public UserRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<bool> CreateUser(CreateUserRequest request)
        {
            return await _mediator.Send(new CreateNewUserCommand(request));
        }

        public async Task<bool> UpdateUser(UpdateUserRequest request)
        {
            return await _mediator.Send(new UpdateUserCommand(request));
        }

        public async Task<bool> UpdateUserAvatar(UpdateUserAvatarCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<UserDto> GetUser(GetUserQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<UserDto> GetUserByEmail(GetUserByEmailQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<bool> VerifyPassword(VerifyPasswordQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<bool> CheckVerificationAcc(CheckVerificationAccountQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<bool> AddAuthorRole(AddAuthorRoleCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<PaginationDto<UserDto>> GetUsersFromSearch(GetUsersSearchRequest request)
        {
            return await _mediator.Send(new GetUsersFromSearchQuery(request));
        }

        public async Task<List<string>> GetRoles(GetRolesQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<bool> UpdatePassword(UpdateUserPasswordCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}