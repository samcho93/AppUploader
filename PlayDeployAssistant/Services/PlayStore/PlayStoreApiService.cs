using System.IO;
using Google.Apis.AndroidPublisher.v3;
using Google.Apis.AndroidPublisher.v3.Data;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Upload;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.PlayStore;

/// <summary>
/// Google Play Developer API v3를 사용해 APK와 스토어 리스팅을 업로드.
/// </summary>
public class PlayStoreApiService : IPlayStoreService
{
    private readonly PlayStoreSettings _settings;
    private readonly ILogger<PlayStoreApiService> _logger;

    public PlayStoreApiService(IOptions<AppSettings> opts, ILogger<PlayStoreApiService> logger)
    {
        _settings = opts.Value.PlayStore;
        _logger = logger;
    }

    private AndroidPublisherService CreatePublisher()
    {
        var credential = GoogleCredential
            .FromFile(_settings.ServiceAccountJsonPath)
            .CreateScoped(AndroidPublisherService.Scope.Androidpublisher);

        return new AndroidPublisherService(
            new BaseClientService.Initializer { HttpClientInitializer = credential });
    }

    public async Task UploadReleaseAsync(
        string apkPath, StoreListing listing, List<string> screenshotPaths,
        string track = "internal", string language = "ko-KR",
        IProgress<string>? progress = null, CancellationToken ct = default)
    {
        using var publisher = CreatePublisher();
        string packageName = _settings.PackageName;

        // 1. Edit 생성
        progress?.Report("Edit 생성 중...");
        var edit = await publisher.Edits.Insert(null, packageName).ExecuteAsync(ct);
        string editId = edit.Id;

        // 2. APK 업로드
        progress?.Report("APK 업로드 중...");
        int versionCode = await UploadApkAsync(publisher, packageName, editId, apkPath, ct);

        // 3. 트랙 설정
        progress?.Report($"트랙 설정: {track}");
        await SetTrackAsync(publisher, packageName, editId, track, versionCode, ct);

        // 4. 리스팅 텍스트 업로드
        progress?.Report("리스팅 텍스트 업로드 중...");
        await UploadListingAsync(publisher, packageName, editId, listing, language, ct);

        // 5. 스크린샷 업로드
        progress?.Report("스크린샷 업로드 중...");
        await UploadScreenshotsAsync(publisher, packageName, editId, screenshotPaths, language, ct);

        // 6. 커밋
        progress?.Report("커밋 중...");
        await publisher.Edits.Commit(packageName, editId).ExecuteAsync(ct);
        progress?.Report("Play Store 업로드 완료!");
    }

    private static async Task<int> UploadApkAsync(
        AndroidPublisherService publisher, string packageName, string editId,
        string apkPath, CancellationToken ct)
    {
        await using var stream = File.OpenRead(apkPath);
        var upload = publisher.Edits.Apks.Upload(packageName, editId, stream, "application/vnd.android.package-archive");
        var result = await upload.UploadAsync(ct);

        if (result.Status == UploadStatus.Failed)
            throw new InvalidOperationException($"APK 업로드 실패: {result.Exception?.Message}");

        return upload.ResponseBody?.VersionCode ?? 0;
    }

    private static async Task SetTrackAsync(
        AndroidPublisherService publisher, string packageName, string editId,
        string track, int versionCode, CancellationToken ct)
    {
        var trackObj = new Track
        {
            Releases =
            [
                new TrackRelease
                {
                    Status = "completed",
                    VersionCodes = [versionCode]
                }
            ]
        };

        await publisher.Edits.Tracks
            .Update(trackObj, packageName, editId, track)
            .ExecuteAsync(ct);
    }

    private static async Task UploadListingAsync(
        AndroidPublisherService publisher, string packageName, string editId,
        StoreListing listing, string language, CancellationToken ct)
    {
        var storeListing = new Listing
        {
            ShortDescription = listing.ShortDescription,
            FullDescription = listing.FullDescription,
            Title = "",
        };

        await publisher.Edits.Listings
            .Update(storeListing, packageName, editId, language)
            .ExecuteAsync(ct);
    }

    private static async Task UploadScreenshotsAsync(
        AndroidPublisherService publisher, string packageName, string editId,
        List<string> screenshotPaths, string language, CancellationToken ct)
    {
        // 기존 스크린샷 삭제
        await publisher.Edits.Images
            .Deleteall(packageName, editId, language, EditsResource.ImagesResource.DeleteallRequest.ImageTypeEnum.PhoneScreenshots)
            .ExecuteAsync(ct);

        foreach (var path in screenshotPaths)
        {
            await using var stream = File.OpenRead(path);
            var upload = publisher.Edits.Images.Upload(
                packageName, editId, language,
                EditsResource.ImagesResource.UploadMediaUpload.ImageTypeEnum.PhoneScreenshots,
                stream, "image/png");
            await upload.UploadAsync(ct);
        }
    }
}
