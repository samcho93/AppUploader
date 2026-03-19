using System.Windows;
using System.Windows.Controls;
using Ookii.Dialogs.Wpf;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class BuildPage : Page
{
    public BuildPage(BuildViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void BrowseProjectPath_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new VistaFolderBrowserDialog
        {
            Description = "Android 프로젝트 폴더를 선택하세요.",
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog() == true && DataContext is BuildViewModel vm)
        {
            vm.ProjectPath = dialog.SelectedPath;
        }
    }
}
