using DTOs.DTO.Course.Module;
using MediatR;
using RequestModels.Course.Module;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class UpdateCourseModuleCommand : IRequest<CourseModuleDto>, IWriteCommand<CourseModuleDto>
    {
        public UpdateCourseModuleCommand(UpdateCourseModuleRequest updateCourseModuleModel)
        {
            UpdateCourseModuleModel = updateCourseModuleModel;
        }

        /// <summary>
        /// 
        /// </summary>
        public UpdateCourseModuleRequest UpdateCourseModuleModel { get; private set; }
    }
}