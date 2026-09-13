using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Content;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Content;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseContentsFromModuleIdQueryHandler
        : IRequestHandler<GetCourseContentsFromModuleIdQuery, List<CourseContentDto>>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseContentsFromModuleIdQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<CourseContentDto>> Handle(GetCourseContentsFromModuleIdQuery request,
            CancellationToken cancellationToken)
        {
            var contents = await _context.CourseContent
                .Where(x => x.CourseModuleId == request.ModuleId)
                .ToListAsync(cancellationToken: cancellationToken);
            if (contents.Any(theme => !theme.ContentFieldProperties.CheckProperties()))
            {
                throw new("Использование свойств содержимого курса не найдены");
            }

            List<CourseContentEntity> orderedContents;
            if (!request.IgnoreFilters)
            {
                orderedContents = contents.Where(x =>
                        string.Equals(x.ContentFieldProperties
                                .GetProperty(FieldPropertyTypesEnum.IsShow)?.Value, "true",
                            StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x =>
                        int.Parse(
                            x.ContentFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ?? ""))
                    .ThenBy(x => x.CreatedAt).ToList();
            }
            else
            {
                orderedContents = contents
                    .OrderBy(x =>
                        int.Parse(
                            x.ContentFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ?? ""))
                    .ThenBy(x => x.CreatedAt).ToList();
            }

            return orderedContents.GetCourseContentDtos();
        }
    }
}