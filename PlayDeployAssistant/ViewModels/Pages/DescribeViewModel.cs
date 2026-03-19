using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.ClaudeApi;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class DescribeViewModel : ObservableObject
{
    private readonly ScreenshotAnalyzerService _analyzer;
    private readonly AppSettingsService _settings;

    public DescribeViewModel(ScreenshotAnalyzerService analyzer, AppSettingsService settings)
    {
        _analyzer = analyzer;
        _settings = settings;
    }

    [ObservableProperty] private string _appName = "";
    [ObservableProperty] private string _language = "ko";
    [ObservableProperty] private string _shortDescription = "";
    [ObservableProperty] private string _fullDescription = "";
    [ObservableProperty] private string _whatsNew = "";
    [ObservableProperty] private string _category = "";
    [ObservableProperty] private string _keywords = "";
    [ObservableProperty] private bool _isAnalyzing;
    [ObservableProperty] private string _statusMessage = "앱 이름을 입력하고 분석을 시작하세요.";

    [RelayCommand(CanExecute = nameof(CanAnalyze))]
    private async Task AnalyzeAsync(CancellationToken ct)
    {
        IsAnalyzing = true;
        StatusMessage = "Claude API로 분석 중...";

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

            var listing = await _analyzer.AnalyzeAsync(screenshots, AppName, Language, ct);

            ShortDescription = listing.ShortDescription;
            FullDescription = listing.FullDescription;
            WhatsNew = listing.WhatsNew;
            Category = listing.Category;
            Keywords = string.Join(", ", listing.Keywords);

            StatusMessage = "분석 완료!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"분석 실패: {ex.Message}";
        }
        finally
        {
            IsAnalyzing = false;
        }
    }

    private bool CanAnalyze() => !IsAnalyzing && !string.IsNullOrWhiteSpace(AppName);

    [RelayCommand]
    private async Task SaveListingAsync(CancellationToken ct)
    {
        try
        {
            var listing = new StoreListing
            {
                ShortDescription = ShortDescription,
                FullDescription = FullDescription,
                WhatsNew = WhatsNew,
                Category = Category,
                Keywords = Keywords.Split(',', StringSplitOptions.TrimEntries).ToList()
            };

            string outputDir = Path.Combine(_settings.Current.OutputBaseDir, "store_listing");
            Directory.CreateDirectory(outputDir);
            string path = Path.Combine(outputDir, "listing.json");
            string json = JsonSerializer.Serialize(listing, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json, ct);
            StatusMessage = $"저장 완료: {path}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"저장 실패: {ex.Message}";
        }
    }
}
