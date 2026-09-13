using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Content;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Content;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class AddCourseContentCommandHandler : IRequestHandler<AddCourseContentCommand, CourseContentDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public AddCourseContentCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseContentDto> Handle(AddCourseContentCommand request, CancellationToken cancellationToken)
        {
            var courseModule = await _context.CourseModule
                                   .FirstOrDefaultAsync(x => x.Id == request.CreateCourseContentRequest.CourseModuleId,
                                       cancellationToken: cancellationToken) ??
                               throw new Exception("Модуль курса не найден");
            
            var newContent = new CourseContentEntity(request.CreateCourseContentRequest.Name,
                request.CreateCourseContentRequest.LinkOnRutube, request.CreateCourseContentRequest.LinkOnVk,
                request.CreateCourseContentRequest.LinkOnYoutube, request.CreateCourseContentRequest.ImgUrl,
                SystemClock.Instance.GetCurrentInstant(),
                courseModule.Id);
            
            newContent.ContentFieldProperties.SetDefault(newContent.Id);

            _context.CourseContent.Add(newContent);
            await _context.CourseContentFieldProperty.AddRangeAsync(newContent.ContentFieldProperties, cancellationToken);

            return newContent.GetCourseContentDto();
        }
    }
}