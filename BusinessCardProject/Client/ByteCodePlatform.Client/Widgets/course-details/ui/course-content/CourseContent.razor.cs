using CourseService.Proto;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Widgets.course_details.ui.course_content;

public partial class CourseContent : IDisposable
{
    [Parameter, EditorRequired] public CourseThemeInfoResponse Course { get; set; } = null!;
    [Parameter] public CourseService.Proto.CourseService.CourseServiceClient CourseGrpc { get; set; } = null!;
    private readonly CancellationTokenSource _lifetime = new();
    private CourseModulesInfoResponse? CourseModules { get; set; }
    private bool _loading = true, _error;
    protected override Task OnInitializedAsync() => LoadAsync();
    private async Task LoadAsync()
    {
        _loading = true; _error = false;
        try { CourseModules = await CourseGrpc.GetCourseModulesByCourseIdAsync(new GetCourseModulesByCourseIdRequest { CourseId = Course.Id }, deadline: DateTime.UtcNow.AddSeconds(20), cancellationToken: _lifetime.Token); }
        catch (Exception) { if (!_lifetime.IsCancellationRequested) _error = true; }
        finally { _loading = false; }
    }
    public void Dispose() { _lifetime.Cancel(); _lifetime.Dispose(); }
}
