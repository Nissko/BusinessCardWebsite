using DTOs.DTO.Pagination;
using DTOs.DTO.User;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Application.Query;
using Services.AuthService.Application.Common.Interfaces;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUsersFromSearchQueryHandler : IRequestHandler<GetUsersFromSearchQuery, PaginationDto<UserDto>>
    {
        private readonly IAuthDbContext _context;

        public GetUsersFromSearchQueryHandler(IAuthDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<PaginationDto<UserDto>> Handle(GetUsersFromSearchQuery request, CancellationToken cancellationToken)
        {
            var query = _context.User.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.SearchRequest.Search))
            {
                var searchTerm = $"%{request.SearchRequest.Search}%";
                query = query.Where(u =>
                    EF.Functions.ILike(u.Name, searchTerm) ||
                    EF.Functions.ILike(u.Surname, searchTerm) ||
                    EF.Functions.ILike(u.NickName, searchTerm) ||
                    EF.Functions.ILike(u.Email, searchTerm)
                );
            }

            var isDescending = request.SearchRequest.SortDirection?.Equals("desc", StringComparison.OrdinalIgnoreCase) == true;
            query = request.SearchRequest.SortBy?.ToLower() switch
            {
                "name" => isDescending
                    ? query.OrderByDescending(u => u.Name)
                    : query.OrderBy(u => u.Name),
                "surname" => isDescending
                    ? query.OrderByDescending(u => u.Surname)
                    : query.OrderBy(u => u.Surname),
                "nickname" => isDescending
                    ? query.OrderByDescending(u => u.NickName)
                    : query.OrderBy(u => u.NickName),
                "email" => isDescending
                    ? query.OrderByDescending(u => u.Email)
                    : query.OrderBy(u => u.Email),
                "createdat" => isDescending
                    ? query.OrderByDescending(u => u.CreatedAt)
                    : query.OrderBy(u => u.CreatedAt),
                _ => isDescending
                    ? query.OrderByDescending(u => u.Id)
                    : query.OrderBy(u => u.Id)
            };

            var page = request.SearchRequest.Page <= 0 ? 1 : request.SearchRequest.Page;
            var pageSize = request.SearchRequest.PageSize <= 0 ? 10 : request.SearchRequest.PageSize;
            var skip = (page - 1) * pageSize;

            query = query.Skip(skip).Take(pageSize);
            var users = await query
                .Select(u => new UserDto
                (
                    u.Id,
                    u.Surname,
                    u.Name,
                    u.NickName,
                    u.Email,
                    u.IsAuthor,
                    u.CreatedAt,
                    u.UpdatedAt,
                    u.DeletedAt,
                    u.VerifyMail,
                    u.AvatarId
                ))
                .ToListAsync(cancellationToken: cancellationToken);

            return new PaginationDto<UserDto>(users, users.Count);
        }
    }
}