using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<PipelineStep> _steps = new(
    [
        new() { Name = "Build", Description = "APK/AAB 빌드", Order = 1 },
        new() { Name = "Capture", Description = "스크린샷 캡처", Order = 2 },
        new() { Name = "Describe", Description = "스토어 설명 생성", Order = 3 },
        new() { Name = "Manual", Description = "사용설명서 생성", Order = 4 },
        new() { Name = "AdMob", Description = "광고 설정", Order = 5 },
        new() { Name = "Upload", Description = "Play Store 업로드", Order = 6 },
    ]);

    [ObservableProperty]
    private string _statusMessage = "파이프라인을 시작하려면 각 단계를 진행하세요.";

    public void UpdateStepStatus(string stepName, StepStatus status, string? message = null)
    {
        var step = Steps.FirstOrDefault(s => s.Name == stepName);
        if (step != null)
        {
            step.Status = status;
            step.StatusMessage = message;
        }
    }
}
