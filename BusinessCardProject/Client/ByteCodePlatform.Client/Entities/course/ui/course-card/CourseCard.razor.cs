using CourseService.Proto;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Entities.course.ui.course_card;

public partial class CourseCard
{
    [Parameter, EditorRequired] public CourseThemeInfoResponse Course { get; set; } = null!;
    [Parameter] public string CategoryName { get; set; } = "Курс";
    [Parameter] public EventCallback<Guid> OnCourseSelected { get; set; }
    private async Task OnSelectClick() { if (Guid.TryParse(Course.Id, out var id)) await OnCourseSelected.InvokeAsync(id); }
}
