using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PlayDeployAssistant.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentPage;

    [ObservableProperty]
    private string _title = "Play Deploy Assistant";

    [ObservableProperty]
    private int _selectedMenuIndex;

    [RelayCommand]
    private void NavigateTo(string pageName)
    {
        // 페이지 네비게이션은 MainWindow.xaml.cs에서 처리
    }
}
