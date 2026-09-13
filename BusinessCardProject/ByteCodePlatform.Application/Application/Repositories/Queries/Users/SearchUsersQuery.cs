using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Users
{
    public class SearchUsersQuery : IRequest<PaginationDto<UserDto>>
    {
        public SearchUsersQuery(int page, int pageSize, string search, string sortBy, string sortDirection)
        {
            Page = page;
            PageSize = pageSize;
            Search = search;
            SortBy = sortBy;
            SortDirection = sortDirection;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Page { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string Search { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string SortBy { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string SortDirection { get; private set; }
    }
}