using BusinessCardProject.Client.Shared.api;
using CourseService.Proto;
using Microsoft.AspNetCore.Components;

namespace BusinessCardProject.Client.Widgets.course_details.ui.course_author
{
    public partial class CourseAuthor : ComponentBase
    {
        [Parameter] public UserAuthorInfo Author { get; set; } = null!;
        [Inject] public GetLinksService GetLinksService { get; set; } = null!;
    }
}