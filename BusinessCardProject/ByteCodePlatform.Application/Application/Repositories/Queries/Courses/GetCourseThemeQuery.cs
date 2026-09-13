using DTOs.DTO.Course.Theme;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseThemeQuery : IRequest<CourseThemeDto>
    {
        public GetCourseThemeQuery(Guid courseId)
        {
            CourseId = courseId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseId { get; private set; }
    }
}