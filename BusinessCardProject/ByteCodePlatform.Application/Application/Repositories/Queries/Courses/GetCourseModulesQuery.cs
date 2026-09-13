using DTOs.DTO.Course.Module;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseModulesQuery : IRequest<List<CourseModuleDto>> { }
}