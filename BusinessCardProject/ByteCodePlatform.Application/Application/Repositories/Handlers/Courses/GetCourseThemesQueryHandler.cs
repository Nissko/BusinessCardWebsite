using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Theme;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Theme;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseThemesQueryHandler : IRequestHandler<GetCourseThemesQuery, List<CourseThemeDto>>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseThemesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<CourseThemeDto>> Handle(GetCourseThemesQuery request, CancellationToken cancellationToken)
        {
            List<CourseThemeEntity> orderedThemes;

            var courseThemesList = await _context.CourseTheme.ToListAsync(cancellationToken: cancellationToken);
            if (courseThemesList.Any(theme => !theme.ThemeFieldProperties.CheckProperties()))
            {
                throw new("Свойства темы курса не найдены");
            }

            if (!request.IgnoreFilters)
            {
                orderedThemes = courseThemesList.Where(x =>
                        string.Equals(x.ThemeFieldProperties
                                .GetProperty(FieldPropertyTypesEnum.IsShow)?.Value, "true",
                            StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x =>
                        int.Parse(x.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ?? ""))
                    .ThenBy(x => x.CreatedAt).ToList();

                return orderedThemes.GetCourseThemeDtos();
            }

            orderedThemes = courseThemesList
                .OrderBy(x =>
                    int.Parse(x.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ?? ""))
                .ThenBy(x => x.CreatedAt).ToList();

            return orderedThemes.GetCourseThemeDtos();
        }
    }
}