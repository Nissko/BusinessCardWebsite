using ByteCodePlatform.Application.Application.Repositories.Queries.Courses;
using DTOs.DTO.Course.Content;
using DTOs.DTO.Course.Module;
using DTOs.DTO.Course.ProgramLanguage;
using DTOs.DTO.Course.Theme;
using RequestModels.Course.Content;
using RequestModels.Course.Module;
using RequestModels.Course.Theme;

namespace ByteCodePlatform.Application.Common.Interfaces.Repositories
{
    public interface ICourseRepository
    {
        #region ProgrammingLanguage

        /// <summary>
        /// Вывод ЯП
        /// </summary>
        Task<List<ProgrammingLanguageDto>> GetProgrammingLanguages();

        #endregion

        #region CourseTheme

        /// <summary>
        /// Добавление темы курса
        /// </summary>
        Task<CourseThemeDto> AddCourseTheme(CreateCourseThemeRequest request);

        /// <summary>
        /// Вывод тем
        /// </summary>
        Task<List<CourseThemeDto>> GetCourseThemes(GetCourseThemesQuery query);

        /// <summary>
        /// Вывод темы по Id
        /// </summary>
        Task<CourseThemeDto> GetCourseTheme(GetCourseThemeQuery query);

        /// <summary>
        /// Изменение информации темы
        /// </summary>
        Task<CourseThemeDto> UpdateCourseTheme(UpdateCourseThemeRequest request);

        /// <summary>
        /// Получение свойст на темы курса
        /// </summary>
        Task<CourseThemePropertiesDto> GetCourseThemeProperties(GetCourseThemePropertiesQuery query);

        #endregion

        #region CourseModule

        /// <summary>
        /// Добавление модуля курса
        /// </summary>
        Task<CourseModuleDto> AddCourseModule(CreateCourseModuleRequest request);

        /// <summary>
        /// Вывод всех модулей курсов
        /// </summary>
        Task<List<CourseModuleDto>> GetCourseModules();

        /// <summary>
        /// Вывод всех модулей курса
        /// </summary>
        Task<List<CourseModuleDto>> GetCourseModulesFromCourse(GetCourseModulesFromCourseQuery query);

        /// <summary>
        /// Изменение модуля курса
        /// </summary>
        Task<CourseModuleDto> UpdateCourseModule(UpdateCourseModuleRequest request);

        /// <summary>
        /// Получение свойств модуля
        /// </summary>
        Task<CourseModulePropertiesDto> GetCourseModuleProperties(GetCourseModulePropertiesQuery query);

        #endregion

        #region CourseContent

        /// <summary>
        /// Добавление контента курса
        /// </summary>
        Task<CourseContentDto> AddCourseContent(CreateCourseContentRequest request);

        /// <summary>
        /// Вывод контента курсов
        /// </summary>
        Task<List<CourseContentDto>> GetCourseContents();

        /// <summary>
        /// Вывод контента модуля
        /// </summary>
        Task<List<CourseContentDto>> GetCourseContentsFromModuleId(GetCourseContentsFromModuleIdQuery query);

        /// <summary>
        /// Изменение контента курса
        /// </summary>
        Task<CourseContentDto> UpdateCourseContent(UpdateCourseContentRequest request);

        /// <summary>
        /// Получение свойств с контента курса
        /// </summary>
        Task<CourseContentPropertiesDto> GetCourseContentProperties(GetCourseContentPropertiesQuery query);

        #endregion
    }
}