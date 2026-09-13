using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Extensions;
using DTOs.DTO.Course.Module;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseModulePropertiesQueryHandler
        : IRequestHandler<GetCourseModulePropertiesQuery, CourseModulePropertiesDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseModulePropertiesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseModulePropertiesDto> Handle(GetCourseModulePropertiesQuery request,
            CancellationToken cancellationToken)
        {
            var courseModuleProperties = await _context.CourseModuleFieldProperty
                                             .AsNoTracking()
                                             .Where(x => x.CourseModuleId == request.CourseModuleId)
                                             .ToListAsync(cancellationToken: cancellationToken) ??
                                         throw new Exception("Свойства модуля курса не найдены");
            return courseModuleProperties.GetCourseModulePropertiesDto();
        }
    }
}