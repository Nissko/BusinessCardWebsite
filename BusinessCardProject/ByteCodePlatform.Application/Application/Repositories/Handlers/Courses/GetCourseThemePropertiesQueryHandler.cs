using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Extensions;
using DTOs.DTO.Course.Theme;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseThemePropertiesQueryHandler : IRequestHandler<GetCourseThemePropertiesQuery, CourseThemePropertiesDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseThemePropertiesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseThemePropertiesDto> Handle(GetCourseThemePropertiesQuery request, CancellationToken cancellationToken)
        {
            var courseThemeProperties = await _context.CourseThemeFieldProperty
                                            .AsNoTracking()
                                            .Where(x => x.CourseThemeId == request.CourseThemeId)
                                            .ToListAsync(cancellationToken: cancellationToken) ??
                                        throw new Exception("Свойства темы курса не найдены");
            return courseThemeProperties.GetCourseThemePropertiesDto();
        }
    }
}