using ByteCodePlatform.Application.Application.Repositories.Queries.Users;
using ByteCodePlatform.Application.Common.Interfaces.GrpcClients;
using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;
using RequestModels.User;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Users
{
    public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, PaginationDto<UserDto>>
    {
        private readonly IAuthGrpcService _authorizationGrpcService;

        public SearchUsersQueryHandler(IAuthGrpcService authorizationGrpcService)
        {
            _authorizationGrpcService = authorizationGrpcService ??
                                        throw new ArgumentNullException(nameof(authorizationGrpcService));
        }

        public async Task<PaginationDto<UserDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            return await _authorizationGrpcService.GetUsersInfoFromSearch(new GetUsersSearchRequest(request.Page,
                request.PageSize, request.Search, request.SortBy, request.SortDirection));
        }
    }
}