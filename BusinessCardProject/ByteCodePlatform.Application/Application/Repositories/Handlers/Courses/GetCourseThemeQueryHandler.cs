using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Theme;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseThemeQueryHandler : IRequestHandler<GetCourseThemeQuery, CourseThemeDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseThemeQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseThemeDto> Handle(GetCourseThemeQuery request, CancellationToken cancellationToken)
        {
            var theme = await _context.CourseTheme.FirstOrDefaultAsync(x => x.Id == request.CourseId,
                            cancellationToken: cancellationToken) ??
                        throw new ArgumentNullException(nameof(request.CourseId), "Тема курса не найдена");

            return theme.ThemeFieldProperties.CheckProperties()
                ? theme.GetCourseThemeDto()
                : throw new Exception("Свойства темы курса не найдены");
        }
    }
}