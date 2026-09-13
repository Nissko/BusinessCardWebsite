using DTOs.DTO.Course.Content;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetCourseContentsQuery : IRequest<List<CourseContentDto>> { }
}