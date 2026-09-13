using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Theme;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class UpdateCourseThemeCommandHandler : IRequestHandler<UpdateCourseThemeCommand, CourseThemeDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public UpdateCourseThemeCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseThemeDto> Handle(UpdateCourseThemeCommand request, CancellationToken cancellationToken)
        {
            var theme = await _context.CourseTheme.FirstOrDefaultAsync(x => x.Id == request.CourseThemeId, cancellationToken: cancellationToken) ??
                        throw new("Тема курса не найдена");
            theme.Update(request.Name, request.Description, request.AvatarUrl, request.Price, request.OldPrice,
                request.ProgrammingLanguageId);

            if (!theme.ThemeFieldProperties.CheckProperties())
                throw new("Свойства темы курса не найдены");

            var isShow = theme.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.IsShow);
            var displayOrder = theme.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder);
            var isFree = theme.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.IsFree);
            var isDiscount = theme.ThemeFieldProperties.GetProperty(FieldPropertyTypesEnum.IsDiscount);

            if (request.IsShow != null)
            {
                isShow?.UpdateValue(request.IsShow?.ToString());
            }

            if (request.IsFree != null)
            {
                isFree?.UpdateValue(request.IsFree?.ToString());
            }

            if (request.DisplayOrder != null)
            {
                displayOrder?.UpdateValue(request.DisplayOrder?.ToString());
            }

            if (request.IsDiscount != null)
            {
                isDiscount?.UpdateValue(request.IsDiscount?.ToString());
            }

            _context.CourseTheme.Update(theme);

            return theme.GetCourseThemeDto();
        }
    }
}