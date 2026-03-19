using System.Windows;
using Microsoft.Win32;
using PlayDeployAssistant.ViewModels.Dialogs;

namespace PlayDeployAssistant.Views.Dialogs;

public partial class KeystoreDialog : Window
{
    public KeystoreDialog(KeystoreDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void BrowseKeystore_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Keystore 파일을 선택하세요.",
            Filter = "Keystore|*.jks;*.keystore|모든 파일|*.*"
        };
        if (dialog.ShowDialog() == true && DataContext is KeystoreDialogViewModel vm)
            vm.KeystorePath = dialog.FileName;
    }
}
