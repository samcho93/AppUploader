using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Services.AdMob;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class AdMobViewModel : ObservableObject
{
    private readonly GradleInjectorService _injector;
    private readonly ManifestInjectorService _manifestInjector;

    public AdMobViewModel(GradleInjectorService injector, ManifestInjectorService manifestInjector)
    {
        _injector = injector;
        _manifestInjector = manifestInjector;
    }

    [ObservableProperty] private string _projectPath = "";
    [ObservableProperty] private string _appId = "";
    [ObservableProperty] private bool _testMode = true;
    [ObservableProperty] private string _selectedAdType = "banner";
    [ObservableProperty] private string _kotlinSnippet = "";
    [ObservableProperty] private bool _isInjecting;
    [ObservableProperty] private string _statusMessage = "AdMob 설정을 입력하세요.";

    public string[] AdTypes => ["banner", "interstitial", "rewarded", "native"];

    [RelayCommand(CanExecute = nameof(CanInject))]
    private async Task InjectAsync(CancellationToken ct)
    {
        IsInjecting = true;
        StatusMessage = "Gradle/Manifest에 AdMob 설정 주입 중...";

        try
        {
            var config = new Models.AdMobConfig
            {
                AppId = AppId,
                TestMode = TestMode
            };

            await _injector.InjectAsync(ProjectPath, config, ct);
            await _manifestInjector.InjectAsync(ProjectPath, AppId, ct);

            string unitId = TestMode
                ? GradleInjectorService.GetTestAdUnitId(SelectedAdType)
                : "";
            KotlinSnippet = _injector.GetKotlinSnippet(SelectedAdType, unitId);

            StatusMessage = "AdMob 설정 주입 완료!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"주입 실패: {ex.Message}";
        }
        finally
        {
            IsInjecting = false;
        }
    }

    private bool CanInject() => !IsInjecting && !string.IsNullOrWhiteSpace(ProjectPath);

    [RelayCommand]
    private void GenerateSnippet()
    {
        string unitId = TestMode
            ? GradleInjectorService.GetTestAdUnitId(SelectedAdType)
            : "";
        KotlinSnippet = _injector.GetKotlinSnippet(SelectedAdType, unitId);
    }
}
