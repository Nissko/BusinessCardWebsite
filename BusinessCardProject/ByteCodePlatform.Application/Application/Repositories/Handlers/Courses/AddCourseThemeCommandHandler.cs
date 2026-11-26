using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Theme;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Theme;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class AddCourseThemeCommandHandler : IRequestHandler<AddCourseThemeCommand, CourseThemeDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public AddCourseThemeCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseThemeDto> Handle(AddCourseThemeCommand request, CancellationToken cancellationToken)
        {
            var programLanguage = await _context.ProgrammingLanguageCategory
                .FindAsync([request.ProgrammingLanguageId],
                    cancellationToken) ?? throw new Exception("Язык программирования не найден");

            var author = await _context.Author.FirstOrDefaultAsync(x => x.Id == request.AuthorId,
                             cancellationToken: cancellationToken) ??
                         throw new Exception("Автор не найден");

            var courseThemeEntity = new CourseThemeEntity(request.Name, request.Description, request.AvatarUrl,
                request.Price,
                request.OldPrice, programLanguage.Id, author.Id,
                SystemClock.Instance.GetCurrentInstant());

            courseThemeEntity.ThemeFieldProperties.SetDefault(courseThemeEntity.Id);

            _context.CourseTheme.Add(courseThemeEntity);
            _context.CourseThemeFieldProperty.AddRange(courseThemeEntity.ThemeFieldProperties);

            return courseThemeEntity.GetCourseThemeDto();
        }
    }
}