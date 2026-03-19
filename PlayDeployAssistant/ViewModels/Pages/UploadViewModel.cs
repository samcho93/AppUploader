using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.PlayStore;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class UploadViewModel : ObservableObject
{
    private readonly PlayStoreApiService _playStore;
    private readonly AppSettingsService _settings;

    public UploadViewModel(PlayStoreApiService playStore, AppSettingsService settings)
    {
        _playStore = playStore;
        _settings = settings;
    }

    [ObservableProperty] private string _apkPath = "";
    [ObservableProperty] private string _selectedTrack = "internal";
    [ObservableProperty] private string _language = "ko-KR";
    [ObservableProperty] private bool _isUploading;
    [ObservableProperty] private string _statusMessage = "업로드할 APK를 선택하세요.";

    public string[] AvailableTracks => TrackManagerService.AvailableTracks;

    [RelayCommand(CanExecute = nameof(CanUpload))]
    private async Task UploadAsync(CancellationToken ct)
    {
        IsUploading = true;
        StatusMessage = "Play Store 업로드 중...";

        try
        {
            // 리스팅 로드
            string listingPath = Path.Combine(
                _settings.Current.OutputBaseDir, "store_listing", "listing.json");
            StoreListing listing;
            if (File.Exists(listingPath))
            {
                string json = await File.ReadAllTextAsync(listingPath, ct);
                listing = JsonSerializer.Deserialize<StoreListing>(json) ?? new();
            }
            else
            {
                listing = new StoreListing();
            }

            // 스크린샷 경로
            string screenshotDir = Path.Combine(_settings.Current.OutputBaseDir, "screenshots");
            var screenshots = Directory.Exists(screenshotDir)
                ? Directory.GetFiles(screenshotDir, "*.png").ToList()
                : [];

            var progress = new Progress<string>(msg =>
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    StatusMessage = msg));

            await _playStore.UploadReleaseAsync(
                ApkPath, listing, screenshots, SelectedTrack, Language, progress, ct);

            StatusMessage = "Play Store 업로드 완료!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"업로드 실패: {ex.Message}";
        }
        finally
        {
            IsUploading = false;
        }
    }

    private bool CanUpload() => !IsUploading && !string.IsNullOrWhiteSpace(ApkPath);
}
