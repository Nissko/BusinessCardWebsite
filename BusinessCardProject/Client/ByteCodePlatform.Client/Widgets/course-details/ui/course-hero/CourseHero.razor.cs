using BusinessCardProject.Client.Shared.api;
using CourseService.Proto;
using Microsoft.AspNetCore.Components;

namespace BusinessCardProject.Client.Widgets.course_details.ui.course_hero
{
    public partial class CourseHero : ComponentBase
    {
        [Parameter, EditorRequired]
        public CourseThemeInfoResponse Course { get; set; } = null!;
        [Inject] private GetLinksService GetLinksService { get; set; } = null!;
    }
}