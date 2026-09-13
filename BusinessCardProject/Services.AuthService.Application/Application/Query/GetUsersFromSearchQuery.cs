using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;
using RequestModels.User;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUsersFromSearchQuery : IRequest<PaginationDto<UserDto>>
    {
        public GetUsersFromSearchQuery(GetUsersSearchRequest searchRequest)
        {
            SearchRequest = searchRequest;
        }

        /// <summary>
        /// 
        /// </summary>
        public GetUsersSearchRequest SearchRequest { get; private set; }
    }
}