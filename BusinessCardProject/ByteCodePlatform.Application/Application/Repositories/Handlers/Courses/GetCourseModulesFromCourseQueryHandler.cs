using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Entities.Course.Module;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Module;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class
        GetCourseModulesFromCourseQueryHandler : IRequestHandler<GetCourseModulesFromCourseQuery, List<CourseModuleDto>>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetCourseModulesFromCourseQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<CourseModuleDto>> Handle(GetCourseModulesFromCourseQuery request,
            CancellationToken cancellationToken)
        {
            var modules = await _context.CourseModule.Where(x => x.CourseThemeId == request.CourseId)
                .ToListAsync(cancellationToken: cancellationToken);
            if (modules.Any(module => !module.ModuleFieldProperties.CheckProperties()))
            {
                throw new("Свойства модуля курса не найдены");
            }

            List<CourseModuleEntity> orderedModules;
            if (!request.IgnoreFilters)
            {
                orderedModules = modules.Where(x =>
                        string.Equals(x.ModuleFieldProperties
                                .GetProperty(FieldPropertyTypesEnum.IsShow)?.Value, "true",
                            StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x =>
                        int.Parse(x.ModuleFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ??
                                  ""))
                    .ThenBy(x => x.CreatedAt).ToList();
            }
            else
            {
                orderedModules = modules
                    .OrderBy(x =>
                        int.Parse(x.ModuleFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder)?.Value ??
                                  ""))
                    .ThenBy(x => x.CreatedAt).ToList();
            }

            return orderedModules.GetCourseModuleDtos();
        }
    }
}