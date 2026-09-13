using DTOs.DTO.Course.Module;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseModulesFromCourseQuery : IRequest<List<CourseModuleDto>>
    {
        public GetCourseModulesFromCourseQuery(Guid courseId, bool ignoreFilters)
        {
            CourseId = courseId;
            IgnoreFilters = ignoreFilters;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IgnoreFilters { get; private set; }
    }
}