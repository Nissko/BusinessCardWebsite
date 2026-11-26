using BusinessCardProject.Client.Shared.api;
using BusinessCardProject.Client.Entities.user.model;
using CourseService.Proto;
using Microsoft.AspNetCore.Components;

namespace BusinessCardProject.Client.Widgets.course_details.ui.course_video_item
{
    public partial class CourseVideoItem : ComponentBase
    {
        [Parameter, EditorRequired]
        public CourseContentInfoResponse VideoCourse { get; set; } = null!;

        [Inject] private UserSettingService UserSettingService { get; set; } = null!;
        [Inject] private NavigationManager NavManager { get; set; } = null!;
        [Inject] private GetLinksService GetLinksService { get; set; } = null!;

        /// <summary>
        /// Ссылка для просмотра видео
        /// </summary>
        private string Link => OnWatchLink();

        [Parameter, EditorRequired]
        public int Index { get; set; }

        private string OnWatchLink()
        {
            var watchingPlatform = UserSettingService.Settings.VideoPlatform?.Platform ?? 0;
            var link = watchingPlatform switch
            {
                0 => VideoCourse.LinkYoutube,
                1 => VideoCourse.LinkRutube,
                2 => VideoCourse.LinkVk,
                _ => VideoCourse.LinkYoutube
            };

            var links = new[] { link, VideoCourse.LinkYoutube, VideoCourse.LinkRutube, VideoCourse.LinkVk };
            return links.FirstOrDefault(value => Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)) ?? string.Empty;
        }

        private static void OnFavoriteClick()
        {
            // TODO: Реализовать добавление в избранное
        }
    }
}
