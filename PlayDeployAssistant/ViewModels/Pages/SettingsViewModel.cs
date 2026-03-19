using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class SettingsViewModel : ObservableObject
{
    private readonly AppSettingsService _settingsService;

    public SettingsViewModel(AppSettingsService settingsService)
    {
        _settingsService = settingsService;
        LoadFromSettings();
    }

    [ObservableProperty] private string _outputBaseDir = "";
    [ObservableProperty] private string _language = "ko";
    [ObservableProperty] private string _claudeApiKey = "";
    [ObservableProperty] private string _claudeModel = "claude-opus-4-5-20251101";
    [ObservableProperty] private int _maxTokens = 4096;
    [ObservableProperty] private string _serviceAccountJsonPath = "";
    [ObservableProperty] private string _packageName = "";
    [ObservableProperty] private string _defaultTrack = "internal";
    [ObservableProperty] private string _statusMessage = "";

    private void LoadFromSettings()
    {
        var s = _settingsService.Current;
        OutputBaseDir = s.OutputBaseDir;
        Language = s.Language;
        ClaudeApiKey = s.ClaudeApi.ApiKey;
        ClaudeModel = s.ClaudeApi.Model;
        MaxTokens = s.ClaudeApi.MaxTokens;
        ServiceAccountJsonPath = s.PlayStore.ServiceAccountJsonPath;
        PackageName = s.PlayStore.PackageName;
        DefaultTrack = s.PlayStore.DefaultTrack;
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            var settings = new AppSettings
            {
                OutputBaseDir = OutputBaseDir,
                Language = Language,
                ClaudeApi = new ClaudeApiSettings
                {
                    ApiKey = ClaudeApiKey,
                    Model = ClaudeModel,
                    MaxTokens = MaxTokens,
                    DescriptionLanguage = Language
                },
                PlayStore = new PlayStoreSettings
                {
                    ServiceAccountJsonPath = ServiceAccountJsonPath,
                    PackageName = PackageName,
                    DefaultTrack = DefaultTrack
                }
            };

            await _settingsService.SaveAsync(settings, ct);
            StatusMessage = "설정이 저장되었습니다.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"저장 실패: {ex.Message}";
        }
    }
}
