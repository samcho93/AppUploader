using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.ViewModels.Dialogs;

public partial class KeystoreDialogViewModel : ObservableObject
{
    [ObservableProperty] private string _keystorePath = "";
    [ObservableProperty] private string _keyAlias = "";
    [ObservableProperty] private string _storePassword = "";
    [ObservableProperty] private string _keyPassword = "";
    [ObservableProperty] private bool _isConfirmed;

    public KeystoreConfig ToConfig() => new()
    {
        Path = KeystorePath,
        Alias = KeyAlias,
        StorePassword = StorePassword,
        KeyPassword = KeyPassword
    };

    [RelayCommand]
    private void Confirm()
    {
        IsConfirmed = true;
    }

    [RelayCommand]
    private void Cancel()
    {
        IsConfirmed = false;
    }
}
