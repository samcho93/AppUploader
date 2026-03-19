using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class UploadPage : Page
{
    public UploadPage(UploadViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void BrowseApk_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "APK/AAB 파일을 선택하세요.",
            Filter = "Android 패키지|*.apk;*.aab|모든 파일|*.*"
        };

        if (dialog.ShowDialog() == true && DataContext is UploadViewModel vm)
        {
            vm.ApkPath = dialog.FileName;
        }
    }
}
