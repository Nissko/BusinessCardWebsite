using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Module;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Module;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class AddCourseModuleCommandHandler : IRequestHandler<AddCourseModuleCommand, CourseModuleDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public AddCourseModuleCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseModuleDto> Handle(AddCourseModuleCommand request, CancellationToken cancellationToken)
        {
            var courseTheme = await _context.CourseTheme.FirstOrDefaultAsync(
                                  x => x.Id == request.CreateCourseModuleRequest.CourseThemeId,
                                  cancellationToken: cancellationToken) ??
                              throw new Exception("Тема курса не найдена");
        
            var newModule = new CourseModuleEntity(request.CreateCourseModuleRequest.Name, courseTheme.Id,
                SystemClock.Instance.GetCurrentInstant());
            newModule.ModuleFieldProperties.SetDefault(newModule.Id);

            _context.CourseModule.Add(newModule);
            await _context.CourseModuleFieldProperty.AddRangeAsync(newModule.ModuleFieldProperties, cancellationToken);

            return newModule.GetCourseModuleDto();
        }
    }
}