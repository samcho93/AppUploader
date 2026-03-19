using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlayDeployAssistant.Models;
using PlayDeployAssistant.Services.Builder;
using PlayDeployAssistant.Services.Settings;

namespace PlayDeployAssistant.ViewModels.Pages;

public partial class BuildViewModel : ObservableObject
{
    private readonly GradleBuilderService _builder;
    private readonly ApkSignerService _signer;
    private readonly AppSettingsService _settings;

    public BuildViewModel(GradleBuilderService builder, ApkSignerService signer,
        AppSettingsService settings)
    {
        _builder = builder;
        _signer = signer;
        _settings = settings;
    }

    [ObservableProperty] private string _projectPath = "";
    [ObservableProperty] private string _gradleTask = "assembleRelease";
    [ObservableProperty] private string? _apkPath;
    [ObservableProperty] private bool _isBuilding;
    [ObservableProperty] private string _statusMessage = "빌드할 Android 프로젝트를 선택하세요.";
    [ObservableProperty] private ObservableCollection<string> _buildLog = [];

    [RelayCommand(CanExecute = nameof(CanBuild))]
    private async Task BuildAsync(CancellationToken ct)
    {
        IsBuilding = true;
        BuildLog.Clear();
        StatusMessage = "빌드 중...";

        try
        {
            var config = new BuildConfig { GradleTask = GradleTask };
            var progress = new Progress<string>(msg =>
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    BuildLog.Add(msg));
            });

            var result = await _builder.BuildAsync(ProjectPath, config, progress, ct);

            if (result.IsSuccess)
            {
                ApkPath = result.ApkPath;
                StatusMessage = $"빌드 성공: {result.ApkPath}";
            }
            else
            {
                StatusMessage = $"빌드 실패: {result.ErrorMessage}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"오류: {ex.Message}";
        }
        finally
        {
            IsBuilding = false;
        }
    }

    private bool CanBuild() => !IsBuilding && !string.IsNullOrWhiteSpace(ProjectPath);

    [RelayCommand]
    private async Task SignApkAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(ApkPath)) return;

        try
        {
            StatusMessage = "APK 서명 중...";
            var ks = new KeystoreConfig
            {
                Path = _settings.Current.Build.KeystorePath,
                Alias = _settings.Current.Build.KeyAlias,
            };
            await _signer.SignApkAsync(ApkPath, ks, ct);
            StatusMessage = "APK 서명 완료!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"서명 실패: {ex.Message}";
        }
    }
}
