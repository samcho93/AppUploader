using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class SettingsPage : Page
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void BrowseOutputDir_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new VistaFolderBrowserDialog
        {
            Description = "출력 디렉터리를 선택하세요.",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog() == true && DataContext is SettingsViewModel vm)
            vm.OutputBaseDir = dialog.SelectedPath;
    }

    private void BrowseServiceAccount_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "서비스 계정 JSON 키 파일을 선택하세요.",
            Filter = "JSON 파일|*.json|모든 파일|*.*"
        };
        if (dialog.ShowDialog() == true && DataContext is SettingsViewModel vm)
            vm.ServiceAccountJsonPath = dialog.FileName;
    }
}
