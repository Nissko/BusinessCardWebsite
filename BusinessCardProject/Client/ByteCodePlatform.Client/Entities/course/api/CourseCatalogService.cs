using CourseService.Proto;
using BusinessCardProject.Client.Entities.course.model;
namespace BusinessCardProject.Client.Entities.course.api;

public sealed class CourseCatalogService(CourseService.Proto.CourseService.CourseServiceClient client)
{
    public async Task<List<CourseThemeInfoResponse>> GetCoursesAsync(CancellationToken cancellationToken)
    {
        var response = await client.GetCourseThemesAsync(new GetCourseThemesRequest(), deadline: DateTime.UtcNow.AddSeconds(20), cancellationToken: cancellationToken);
        return response.CourseThemes.ToList();
    }

    public async Task<IReadOnlyList<CourseCategory>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        var response = await client.GetProgrammingLanguagesAsync(new GetProgrammingLanguagesRequest(), deadline: DateTime.UtcNow.AddSeconds(20), cancellationToken: cancellationToken);
        return response.ProgrammingLanguages.Select(c => new CourseCategory(c.Id, c.Name)).ToList();
    }
}
