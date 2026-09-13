using ByteCodePlatform.Application.Application.Repositories.Commands.Courses;
using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using ByteCodePlatform.Application.Common.Interfaces.Repositories;
using DTOs.DTO.Course.Content;
using DTOs.DTO.Course.Module;
using DTOs.DTO.Course.ProgramLanguage;
using DTOs.DTO.Course.Theme;
using MediatR;
using RequestModels.Course.Content;
using RequestModels.Course.Module;
using RequestModels.Course.Theme;

namespace ByteCodePlatform.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly IMediator _mediator;

        public CourseRepository(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        #region ProgrammingLanguage

        public async Task<List<ProgrammingLanguageDto>> GetProgrammingLanguages()
        {
            return await _mediator.Send(new GetProgrammingLanguagesQuery());
        }

        #endregion

        #region CourseTheme

        public async Task<CourseThemeDto> AddCourseTheme(CreateCourseThemeRequest request)
        {
            var newCourseTheme = await _mediator.Send(new AddCourseThemeCommand(request.ProgrammingLanguageId,
                request.AuthorId, request.Name, request.Description, request.AvatarUrl, request.Price,
                request.OldPrice)) ?? throw new Exception("Произошла ошибка при добавлении новой темы курса");

            return newCourseTheme;
        }

        public async Task<List<CourseThemeDto>> GetCourseThemes(GetCourseThemesQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<CourseThemeDto> GetCourseTheme(GetCourseThemeQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<CourseThemeDto> UpdateCourseTheme(UpdateCourseThemeRequest request)
        {
            return await _mediator.Send(new UpdateCourseThemeCommand(request.Id, request.Name, request.Description,
                request.AvatarUrl, request.Price, request.OldPrice, request.ProgrammingLanguageId, request.IsShow,
                request.DisplayOrder, request.IsFree, request.IsDiscount));
        }

        public async Task<CourseThemePropertiesDto> GetCourseThemeProperties(GetCourseThemePropertiesQuery query)
        {
            return await _mediator.Send(query);
        }

        #endregion

        #region CourseModule

        public async Task<CourseModuleDto> AddCourseModule(CreateCourseModuleRequest request)
        {
            return await _mediator.Send(new AddCourseModuleCommand(request));
        }

        public async Task<List<CourseModuleDto>> GetCourseModules()
        {
            return await _mediator.Send(new GetCourseModulesQuery());
        }

        public async Task<List<CourseModuleDto>> GetCourseModulesFromCourse(GetCourseModulesFromCourseQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<CourseModuleDto> UpdateCourseModule(UpdateCourseModuleRequest request)
        {
            return await _mediator.Send(new UpdateCourseModuleCommand(request));
        }

        public async Task<CourseModulePropertiesDto> GetCourseModuleProperties(GetCourseModulePropertiesQuery query)
        {
            return await _mediator.Send(query);
        }

        #endregion

        #region CourseContent

        public async Task<CourseContentDto> AddCourseContent(CreateCourseContentRequest request)
        {
            return await _mediator.Send(new AddCourseContentCommand(request));
        }

        public async Task<List<CourseContentDto>> GetCourseContents()
        {
            return await _mediator.Send(new GetCourseContentsQuery());
        }

        public async Task<List<CourseContentDto>> GetCourseContentsFromModuleId(GetCourseContentsFromModuleIdQuery query)
        {
            return await _mediator.Send(query);
        }

        public async Task<CourseContentDto> UpdateCourseContent(UpdateCourseContentRequest request)
        {
            return await _mediator.Send(new UpdateCourseContentCommand(request));
        }

        public async Task<CourseContentPropertiesDto> GetCourseContentProperties(GetCourseContentPropertiesQuery query)
        {
            return await _mediator.Send(query);
        }

        #endregion
    }
}