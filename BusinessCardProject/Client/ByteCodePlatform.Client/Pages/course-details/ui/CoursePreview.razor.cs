using CourseService.Proto;
using Grpc.Core;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Pages.course_details.ui;

public partial class CoursePreview : IDisposable
{
    [Parameter] public Guid Id { get; set; }
    private CourseThemeInfoResponse? CourseThemeInfo { get; set; }
    private CancellationTokenSource? _request;
    private bool _loading = true, _error, _notFound;
    protected override Task OnParametersSetAsync() => LoadAsync();
    private async Task LoadAsync()
    {
        _request?.Cancel(); _request?.Dispose();
        var request = _request = new CancellationTokenSource();
        _loading = true; _error = false; _notFound = false; CourseThemeInfo = null;
        try
        {
            var course = await CourseGrpc.GetCourseThemeByIdAsync(new GetCourseThemeByIdRequest { Id = Id.ToString() }, deadline: DateTime.UtcNow.AddSeconds(20), cancellationToken: request.Token);
            if (!request.IsCancellationRequested)
            {
                if (string.IsNullOrEmpty(course.Id)) _notFound = true;
                else CourseThemeInfo = course;
            }
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound) { if (!request.IsCancellationRequested) _notFound = true; }
        catch (Exception) { if (!request.IsCancellationRequested) _error = true; }
        finally { if (!request.IsCancellationRequested) _loading = false; }
    }
    public void Dispose() { _request?.Cancel(); _request?.Dispose(); }
}
