using DTOs.DTO.Course.Content;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseContentPropertiesQuery : IRequest<CourseContentPropertiesDto>
    {
        public GetCourseContentPropertiesQuery(Guid courseContentId)
        {
            CourseContentId = courseContentId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseContentId { get; private set; }
    }
}