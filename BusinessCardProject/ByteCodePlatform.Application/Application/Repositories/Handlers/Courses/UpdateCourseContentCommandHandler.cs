using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Content;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class UpdateCourseContentCommandHandler : IRequestHandler<UpdateCourseContentCommand, CourseContentDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public UpdateCourseContentCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseContentDto> Handle(UpdateCourseContentCommand request, CancellationToken cancellationToken)
        {
            var courseModule = await _context.CourseModule
                                   .FirstOrDefaultAsync(x => x.Id == request.UpdateCourseContent.CourseModuleId,
                                       cancellationToken: cancellationToken)
                               ?? null;
            var content = await _context.CourseContent
                              .FirstOrDefaultAsync(x => x.Id == request.UpdateCourseContent.Id,
                                  cancellationToken: cancellationToken) ??
                          throw new("Содержание курса не найдено");
        
            content.Update(request.UpdateCourseContent.Name, request.UpdateCourseContent.LinkOnRutube,
                request.UpdateCourseContent.LinkOnVk, request.UpdateCourseContent.LinkOnYoutube,
                request.UpdateCourseContent.ImgUrl,
                courseModule?.Id);

            if (!content.ContentFieldProperties.CheckProperties())
            {
                throw new("Использование свойств содержимого курса не найдены");
            }

            var isShow = content.ContentFieldProperties.GetProperty(FieldPropertyTypesEnum.IsShow);
            var displayOrder = content.ContentFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder);

            isShow?.UpdateValue(request.UpdateCourseContent.IsShow?.ToString());
            displayOrder?.UpdateValue(request.UpdateCourseContent.DisplayOrder?.ToString());

            _context.CourseContent.Update(content);

            return content.GetCourseContentDto();
        }
    }
}