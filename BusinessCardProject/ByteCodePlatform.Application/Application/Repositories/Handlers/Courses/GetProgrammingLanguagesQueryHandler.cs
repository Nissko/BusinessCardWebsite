using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Domain.Extensions;
using DTOs.DTO.Course.ProgramLanguage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Courses
{
    public class
        GetProgrammingLanguagesQueryHandler : IRequestHandler<GetProgrammingLanguagesQuery, List<ProgrammingLanguageDto>>
    {
        private readonly IByteCodeCoreDbContext _context;

        public GetProgrammingLanguagesQueryHandler(IByteCodeCoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<ProgrammingLanguageDto>> Handle(GetProgrammingLanguagesQuery request,
            CancellationToken cancellationToken)
        {
            var programmingLanguages = await _context.ProgrammingLanguageCategory
                .ToListAsync(cancellationToken: cancellationToken);
            return programmingLanguages.GetProgrammingLanguageDtos();
        }
    }
}