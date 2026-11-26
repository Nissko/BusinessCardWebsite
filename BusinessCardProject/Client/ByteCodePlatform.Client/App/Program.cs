using BusinessCardProject.Client.Shared.api;
using BusinessCardProject.Client.Entities.user.model;
using BusinessCardProject.Client.App;
using BusinessCardProject.Client.Shared.session;
using Grpc.Net.Client.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
// CreateDefault loads appsettings.json and the current environment's settings.

var config = builder.Configuration
             ?? throw new InvalidOperationException("Configuration is not initialized.");

var authServiceUrl = config["Services:AuthorizationServiceUrl"]
              ?? throw new InvalidOperationException("AuthorizationServiceUrl is not initialized.");

var courseServiceUrl = config["Services:CourseServiceBaseUrl"]
                ?? throw new InvalidOperationException("CourseServiceBaseUrl is not initialized.");

var fileServiceUrl = config["Services:FileServiceBaseUrl"]
                ?? throw new InvalidOperationException("FileServiceBaseUrl is not initialized.");

builder.Services.AddMudServices(options =>
{
    options.SnackbarConfiguration.ClearAfterNavigation = true;
    options.SnackbarConfiguration.PreventDuplicates = true;
    options.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomRight;
});
builder.Services.AddMudBlazorResizeListener();
builder.Services.AddScoped<BusinessCardProject.Client.Entities.course.api.CourseCatalogService>();

/* Инициализация кэша и сервисов */
builder.Services.AddScoped<UserSettingService>();
builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<FileUploadService>();
builder.Services.AddScoped<GetLinksService>();
builder.Services.AddSingleton<TokenStore>();
builder.Services.AddScoped<AuthenticationInterceptor>();
builder.Services.AddScoped<ClientAuthenticationService>();

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHttpClient("AuthRefreshClient", client => client.BaseAddress = new Uri(authServiceUrl))
    .ConfigurePrimaryHttpMessageHandler(() => new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler()));

HttpMessageHandler CreateAuthHandler(IServiceProvider sp)
{
    var authHandler = new AuthenticationDelegatingHandler(
        sp,
        sp.GetRequiredService<ILogger<AuthenticationDelegatingHandler>>()
    )
    {
        InnerHandler = new HttpClientHandler()
    };

    return new GrpcWebHandler(GrpcWebMode.GrpcWeb, authHandler);
}

builder.Services.AddGrpcClient<AuthorizationService.Proto.AuthorizationService.AuthorizationServiceClient>(options =>
    {
        options.Address = new Uri(authServiceUrl);
    })
    .ConfigurePrimaryHttpMessageHandler(CreateAuthHandler);

builder.Services.AddGrpcClient<FilesService.Proto.FilesService.FilesServiceClient>(options =>
    {
        options.Address = new Uri(fileServiceUrl);
    })
    .ConfigurePrimaryHttpMessageHandler(CreateAuthHandler)
    .AddInterceptor(sp => sp.GetRequiredService<AuthenticationInterceptor>());

builder.Services.AddGrpcClient<CourseService.Proto.CourseService.CourseServiceClient>(options =>
    {
        options.Address = new Uri(courseServiceUrl);
    })
    .ConfigurePrimaryHttpMessageHandler(CreateAuthHandler)
    .AddInterceptor(sp => sp.GetRequiredService<AuthenticationInterceptor>());

builder.Logging.SetMinimumLevel(LogLevel.Warning);

var host = builder.Build();
await host.Services.GetRequiredService<TokenStore>().InitializeAsync();

var userSettings = host.Services.GetRequiredService<UserSettingService>();
await userSettings.Load();

userSettings.SetAuthorizationGrpcClient(host.Services
    .GetRequiredService<AuthorizationService.Proto.AuthorizationService.AuthorizationServiceClient>());
userSettings.SetTokenStorage(host.Services.GetRequiredService<TokenStore>());

var auth = host.Services.GetRequiredService<ClientAuthenticationService>();
// Public pages remain available when no valid session exists.
await auth.ValidateTokenOnLoad();

await host.RunAsync();
