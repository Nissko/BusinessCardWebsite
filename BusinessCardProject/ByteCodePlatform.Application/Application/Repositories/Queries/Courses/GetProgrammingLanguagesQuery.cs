using DTOs.DTO.Course.ProgramLanguage;
using MediatR;

namespace ByteCodePlatform.Application.Application.Repositories.Queries.Courses
{
    public class GetProgrammingLanguagesQuery : IRequest<List<ProgrammingLanguageDto>> { }
}