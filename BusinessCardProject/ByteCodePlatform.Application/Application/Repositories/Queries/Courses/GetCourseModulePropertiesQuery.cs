using DTOs.DTO.Course.Module;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseModulePropertiesQuery : IRequest<CourseModulePropertiesDto>
    {
        public GetCourseModulePropertiesQuery(Guid courseModuleId)
        {
            CourseModuleId = courseModuleId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseModuleId { get; private set; }
    }
}