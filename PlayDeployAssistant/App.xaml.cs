using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlayDeployAssistant.Infrastructure;
using PlayDeployAssistant.Views;
using PlayDeployAssistant.Views.Dialogs;
using PlayDeployAssistant.Views.Pages;

namespace PlayDeployAssistant;

public partial class App : Application
{
    private IServiceProvider _services = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        services.AddPlayDeployServices(config);

        // Views (Transient)
        services.AddTransient<MainWindow>();
        services.AddTransient<DashboardPage>();
        services.AddTransient<BuildPage>();
        services.AddTransient<CapturePage>();
        services.AddTransient<DescribePage>();
        services.AddTransient<ManualPage>();
        services.AddTransient<AdMobPage>();
        services.AddTransient<UploadPage>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<HelpPage>();
        services.AddTransient<KeystoreDialog>();

        // Logging
        services.AddLogging();

        _services = services.BuildServiceProvider();

        var mainWindow = _services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
