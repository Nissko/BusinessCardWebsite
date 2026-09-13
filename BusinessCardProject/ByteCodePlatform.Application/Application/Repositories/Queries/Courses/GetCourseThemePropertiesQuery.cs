using DTOs.DTO.Course.Theme;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseThemePropertiesQuery : IRequest<CourseThemePropertiesDto>
    {
        public GetCourseThemePropertiesQuery(Guid courseThemeId)
        {
            CourseThemeId = courseThemeId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseThemeId { get; private set; }
    }
}