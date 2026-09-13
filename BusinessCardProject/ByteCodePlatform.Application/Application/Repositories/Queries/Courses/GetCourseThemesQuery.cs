using DTOs.DTO.Course.Theme;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseThemesQuery : IRequest<List<CourseThemeDto>>
    {
        public GetCourseThemesQuery(bool ignoreFilters)
        {
            IgnoreFilters = ignoreFilters;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IgnoreFilters { get; private set; }
    }
}