using DTOs.DTO.Course.Content;
using MediatR;
using RequestModels.Course.Content;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class AddCourseContentCommand : IRequest<CourseContentDto>, IWriteCommand<CourseContentDto>
    {
        public AddCourseContentCommand(CreateCourseContentRequest createCourseContentRequest)
        {
            CreateCourseContentRequest = createCourseContentRequest;
        }

        /// <summary>
        /// 
        /// </summary>
        public CreateCourseContentRequest  CreateCourseContentRequest { get; private set; }
    }
}