using DTOs.DTO.Course.Content;
using MediatR;
using RequestModels.Course.Content;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class UpdateCourseContentCommand : IRequest<CourseContentDto>, IWriteCommand<CourseContentDto>
    {
        public UpdateCourseContentCommand(UpdateCourseContentRequest updateCourseContent)
        {
            UpdateCourseContent = updateCourseContent;
        }

        /// <summary>
        /// 
        /// </summary>
        public UpdateCourseContentRequest UpdateCourseContent { get; private set; }
    }
}