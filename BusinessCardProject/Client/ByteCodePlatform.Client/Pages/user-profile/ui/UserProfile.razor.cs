using BusinessCardProject.Client.Entities.user.model;
using AuthorizationService.Proto;
using BusinessCardProject.Client.Shared.session;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BusinessCardProject.Client.Pages.user_profile.ui
{
    public partial class UserProfile : ComponentBase, IAsyncDisposable
    {
        [Inject] private ClientAuthenticationService AuthenticationService { get; set; } = null!;
        [Inject] private UserProfileService UserProfileService { get; set; } = null!;

        private UserInfoResponse? _userInfo;
        private bool _loading = true, _error;
        private bool IsAuthenticated => !string.IsNullOrEmpty(AuthenticationService.GetAccessToken());

        protected override void OnInitialized()
        {
            UserProfileService.OnUserProfileChanged += RefreshUserAvatarEvent;
        }

        protected override async Task OnInitializedAsync()
        {
            if (!IsAuthenticated) { _loading = false; return; }
            try
            {
                _userInfo = UserProfileService.UserInCache ?? await AuthenticationService.GetCurrentUser();
                if (_userInfo != null)
                    UserProfileService.SetUserInCache(_userInfo);
                _error = _userInfo == null;
            }
            catch { _error = true; }
            finally { _loading = false; }
        }

        private async Task RefreshUserAvatarEvent()
        {
            var isAuth = !string.IsNullOrEmpty(AuthenticationService.GetAccessToken());
            if (!isAuth) return;

            try
            {
                _userInfo = await AuthenticationService.GetCurrentUser();
                if (_userInfo != null) UserProfileService.SetUserInCache(_userInfo);
                _error = _userInfo == null;
            }
            catch { _error = true; }

            StateHasChanged();
        }

        public ValueTask DisposeAsync()
        {
            try
            {
                UserProfileService.OnUserProfileChanged -= RefreshUserAvatarEvent;
                GC.SuppressFinalize(this);
                return ValueTask.CompletedTask;
            }
            catch (Exception exception)
            {
                return ValueTask.FromException(exception);
            }
        }
    }
}
