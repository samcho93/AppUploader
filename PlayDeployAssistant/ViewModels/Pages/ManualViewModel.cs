using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Services.ClaudeApi;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class ManualViewModel : ObservableObject
{
    private readonly ManualGeneratorService _generator;
    private readonly AppSettingsService _settings;

    public ManualViewModel(ManualGeneratorService generator, AppSettingsService settings)
    {
        _generator = generator;
        _settings = settings;
    }

    [ObservableProperty] private string _appName = "";
    [ObservableProperty] private string _language = "ko";
    [ObservableProperty] private bool _isGenerating;
    [ObservableProperty] private string _statusMessage = "앱 이름을 입력하고 사용설명서를 생성하세요.";
    [ObservableProperty] private string _markdownPreview = "";
    [ObservableProperty] private string? _markdownPath;
    [ObservableProperty] private string? _docxPath;

    [RelayCommand(CanExecute = nameof(CanGenerate))]
    private async Task GenerateAsync(CancellationToken ct)
    {
        IsGenerating = true;
        StatusMessage = "사용설명서 생성 중...";

        try
        {
            string screenshotDir = Path.Combine(_settings.Current.OutputBaseDir, "screenshots");
            var screenshots = Directory.Exists(screenshotDir)
                ? Directory.GetFiles(screenshotDir, "*.png").ToList()
                : [];

            if (screenshots.Count == 0)
            {
                StatusMessage = "스크린샷이 없습니다. Capture 단계를 먼저 수행하세요.";
                return;
            }

            string outputDir = Path.Combine(_settings.Current.OutputBaseDir, "manual");
            var progress = new Progress<string>(msg =>
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    StatusMessage = msg));

            var result = await _generator.GenerateAsync(
                screenshots, AppName, Language, outputDir, progress, ct);

            MarkdownPath = result.MarkdownPath;
            DocxPath = result.DocxPath;
            MarkdownPreview = await File.ReadAllTextAsync(result.MarkdownPath, ct);

            StatusMessage = "사용설명서 생성 완료!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"생성 실패: {ex.Message}";
        }
        finally
        {
            IsGenerating = false;
        }
    }

    private bool CanGenerate() => !IsGenerating && !string.IsNullOrWhiteSpace(AppName);
}
