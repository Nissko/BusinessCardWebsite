using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Module;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class GetCourseModulesQueryHandler : IRequestHandler<GetCourseModulesQuery, List<CourseModuleDto>>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseModulesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw  new ArgumentNullException(nameof(context));
        }

        public async Task<List<CourseModuleDto>> Handle(GetCourseModulesQuery request, CancellationToken cancellationToken)
        {
            var modules = await _context.CourseModule.ToListAsync(cancellationToken: cancellationToken);
            if (modules.Any(module => !module.ModuleFieldProperties.CheckProperties()))
            {
                throw new("Свойства модуля курса не найдены");
            }

            var orderedModules = modules.Where(x =>
                    string.Equals(x.ModuleFieldProperties
                            .GetProperty(FieldPropertyTypesEnum.IsShow)?.Value, "true",
                        StringComparison.InvariantCultureIgnoreCase))
                .OrderBy(x =>
                    int.Parse(x.ModuleFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ?? ""))
                .ThenBy(x => x.CreatedAt).ToList();

            return orderedModules.GetCourseModuleDtos();
        }
    }
}