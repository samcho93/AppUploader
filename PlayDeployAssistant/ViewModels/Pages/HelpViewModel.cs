using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class HelpViewModel : ObservableObject
{
    [ObservableProperty]
    private int _selectedSectionIndex;

    public static string[] SectionTitles =>
    [
        "시작하기",
        "환경 설정",
        "Step 1: Build",
        "Step 2: Capture",
        "Step 3: Describe",
        "Step 4: Manual",
        "Step 5: AdMob",
        "Step 6: Upload",
        "문제 해결 (FAQ)"
    ];

    [RelayCommand]
    private void NavigateToSection(string sectionIndex)
    {
        if (int.TryParse(sectionIndex, out int idx))
            SelectedSectionIndex = idx;
    }
}
