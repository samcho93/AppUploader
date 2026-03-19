using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.AdMob;
using PlayDeployAssistant.Services.Builder;
using PlayDeployAssistant.Services.Capture;
using PlayDeployAssistant.Services.ClaudeApi;
using PlayDeployAssistant.Services.PlayStore;
using PlayDeployAssistant.Services.Settings;
using PlayDeployAssistant.ViewModels;
using PlayDeployAssistant.ViewModels.Dialogs;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlayDeployServices(
        this IServiceCollection services, IConfiguration config)
    {
        services.Configure<AppSettings>(config.GetSection("AppSettings"));

        // Infrastructure
        services.AddSingleton<ProcessRunner>();
        services.AddHttpClient<ClaudeApiService>();

        // Services
        services.AddSingleton<GradleBuilderService>();
        services.AddSingleton<ApkSignerService>();
        services.AddSingleton<AdbService>();
        services.AddSingleton<EmulatorService>();
        services.AddSingleton<ScreenshotResizerService>();
        services.AddSingleton<ScreenshotAnalyzerService>();
        services.AddSingleton<DescriptionWriterService>();
        services.AddSingleton<ManualGeneratorService>();
        services.AddSingleton<GradleInjectorService>();
        services.AddSingleton<ManifestInjectorService>();
        services.AddSingleton<PlayStoreApiService>();
        services.AddSingleton<AppSettingsService>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<BuildViewModel>();
        services.AddTransient<CaptureViewModel>();
        services.AddTransient<DescribeViewModel>();
        services.AddTransient<ManualViewModel>();
        services.AddTransient<AdMobViewModel>();
        services.AddTransient<UploadViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<HelpViewModel>();
        services.AddTransient<KeystoreDialogViewModel>();

        return services;
    }
}
