using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Enums;
using ByteCodePlatform.Domain.Extensions;
using ByteCodePlatform.Domain.Extensions.Course;
using DTOs.DTO.Course.Module;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class UpdateCourseModuleCommandHandler : IRequestHandler<UpdateCourseModuleCommand, CourseModuleDto>
    {
        private readonly IByteCodeCoreDbContext _context;

        public UpdateCourseModuleCommandHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseModuleDto> Handle(UpdateCourseModuleCommand request,
            CancellationToken cancellationToken)
        {
            var module = await _context.CourseModule
                             .FirstOrDefaultAsync(x => x.Id == request.UpdateCourseModuleModel.Id,
                                 cancellationToken: cancellationToken) ??
                         throw new("Модуль курса не найден");

            module.Update(request.UpdateCourseModuleModel.Name, request.UpdateCourseModuleModel.CourseThemeId);
            if (!module.ModuleFieldProperties.CheckProperties())
                throw new("Использование свойств содержимого курса не найдены");

            var isShow = module.ModuleFieldProperties.GetProperty(FieldPropertyTypesEnum.IsShow);
            var displayOrder = module.ModuleFieldProperties.GetProperty(FieldPropertyTypesEnum.DisplayOrder);

            isShow?.UpdateValue(request.UpdateCourseModuleModel.IsShow?.ToString());
            displayOrder?.UpdateValue(request.UpdateCourseModuleModel.DisplayOrder?.ToString());

            _context.CourseModule.Update(module);

            return module.GetCourseModuleDto();
        }
    }
}