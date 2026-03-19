using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.Capture;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class CaptureViewModel : ObservableObject
{
    private readonly AdbService _adb;
    private readonly ScreenshotResizerService _resizer;
    private readonly AppSettingsService _settings;

    public CaptureViewModel(AdbService adb, ScreenshotResizerService resizer,
        AppSettingsService settings)
    {
        _adb = adb;
        _resizer = resizer;
        _settings = settings;
    }

    [ObservableProperty] private ObservableCollection<string> _deviceList = [];
    [ObservableProperty] private ObservableCollection<ScreenshotItem> _screenshots = [];
    [ObservableProperty] private string? _selectedDevice;
    [ObservableProperty] private bool _isCapturing;
    [ObservableProperty] private string _statusMessage = "디바이스를 선택하세요.";

    [RelayCommand]
    private async Task RefreshDevicesAsync(CancellationToken ct)
    {
        DeviceList.Clear();
        var devices = await _adb.GetDevicesAsync(ct);
        foreach (var d in devices) DeviceList.Add(d);
        StatusMessage = devices.Count > 0
            ? $"{devices.Count}개 디바이스 발견"
            : "연결된 디바이스 없음";
    }

    [RelayCommand(CanExecute = nameof(CanCapture))]
    private async Task CaptureScreenshotAsync(CancellationToken ct)
    {
        IsCapturing = true;
        try
        {
            int index = Screenshots.Count + 1;
            string outputDir = System.IO.Path.Combine(
                _settings.Current.OutputBaseDir, "screenshots");
            string path = await _adb.CaptureOnceAsync(outputDir, index, SelectedDevice, ct);

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                Screenshots.Add(new ScreenshotItem(index, path)));

            StatusMessage = $"스크린샷 {index}장 캡처 완료";
        }
        catch (Exception ex)
        {
            StatusMessage = $"캡처 실패: {ex.Message}";
        }
        finally
        {
            IsCapturing = false;
        }
    }

    private bool CanCapture() => SelectedDevice != null && !IsCapturing;
}
