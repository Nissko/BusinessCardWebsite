using DTOs.DTO.Course.Content;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseContentsFromModuleIdQuery : IRequest<List<CourseContentDto>>
    {
        public GetCourseContentsFromModuleIdQuery(Guid moduleId, bool ignoreFilters)
        {
            ModuleId = moduleId;
            IgnoreFilters = ignoreFilters;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid ModuleId { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IgnoreFilters { get; private set; }
    }
}