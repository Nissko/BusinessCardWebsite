using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Extensions;
using DTOs.DTO.Course.Content;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseContentPropertiesQueryHandler : IRequestHandler<GetCourseContentPropertiesQuery,CourseContentPropertiesDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseContentPropertiesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseContentPropertiesDto> Handle(GetCourseContentPropertiesQuery request, CancellationToken cancellationToken)
        {
            var courseContentProperties = await _context.CourseContentFieldProperty
                                              .AsNoTracking()
                                              .Where(x => x.CourseContentId == request.CourseContentId)
                                              .ToListAsync(cancellationToken: cancellationToken) ??
                                          throw new Exception("Свойства содержимого курса не найдены");
            return courseContentProperties.GetCourseContentPropertiesDto();
        }
    }
}