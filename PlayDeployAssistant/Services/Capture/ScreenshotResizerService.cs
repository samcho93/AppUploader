using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace PlayDeployAssistant.Services.Capture;

/// <summary>
/// Play Store 규격으로 스크린샷을 리사이즈하는 서비스.
/// </summary>
public class ScreenshotResizerService
{
    public async Task<string> ResizeAsync(
        string inputPath, string format, string outputDir, CancellationToken ct = default)
    {
        if (!AdbService.PlayStoreSizes.TryGetValue(format, out var size))
            throw new ArgumentException($"지원하지 않는 포맷: {format}");

        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir,
            $"{Path.GetFileNameWithoutExtension(inputPath)}_{format}.png");

        using var image = await Image.LoadAsync(inputPath, ct);
        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Size = new Size(size.w, size.h),
            Mode = ResizeMode.Max
        }));

        await image.SaveAsPngAsync(outputPath, ct);
        return outputPath;
    }

    public async Task<List<string>> ResizeAllAsync(
        List<string> inputPaths, List<string> formats, string outputDir,
        IProgress<string>? progress = null, CancellationToken ct = default)
    {
        var results = new List<string>();
        foreach (var path in inputPaths)
        {
            foreach (var format in formats)
            {
                progress?.Report($"리사이즈 중: {Path.GetFileName(path)} → {format}");
                string resized = await ResizeAsync(path, format, outputDir, ct);
                results.Add(resized);
            }
        }
        return results;
    }
}
