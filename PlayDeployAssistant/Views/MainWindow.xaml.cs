using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PlayDeployAssistant.ViewModels;
using PlayDeployAssistant.Views.Pages;

namespace PlayDeployAssistant.Views;

public partial class MainWindow : Window
{
    private readonly IServiceProvider _services;

    public MainWindow(IServiceProvider services, MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        _services = services;

        // 기본 페이지: Dashboard
        NavMenu.SelectedIndex = 0;
    }

    private void NavMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavMenu.SelectedItem is not ListBoxItem item) return;

        var tag = item.Tag?.ToString();
        Page? page = tag switch
        {
            "Dashboard" => _services.GetRequiredService<DashboardPage>(),
            "Build" => _services.GetRequiredService<BuildPage>(),
            "Capture" => _services.GetRequiredService<CapturePage>(),
            "Describe" => _services.GetRequiredService<DescribePage>(),
            "Manual" => _services.GetRequiredService<ManualPage>(),
            "AdMob" => _services.GetRequiredService<AdMobPage>(),
            "Upload" => _services.GetRequiredService<UploadPage>(),
            "Settings" => _services.GetRequiredService<SettingsPage>(),
            "Help" => _services.GetRequiredService<HelpPage>(),
            _ => null
        };

        if (page != null)
            ContentFrame.Navigate(page);
    }
}
