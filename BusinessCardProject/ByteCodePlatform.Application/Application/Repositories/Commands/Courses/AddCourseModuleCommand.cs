using DTOs.DTO.Course.Module;
using MediatR;
using RequestModels.Course.Module;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class AddCourseModuleCommand : IRequest<CourseModuleDto>, IWriteCommand<CourseModuleDto>
    {
        public AddCourseModuleCommand(CreateCourseModuleRequest createCourseModuleRequest)
        {
            CreateCourseModuleRequest = createCourseModuleRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public CreateCourseModuleRequest CreateCourseModuleRequest { get; private set; }
    }
}