using System.IO;
using System.Text.RegularExpressions;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.AdMob;

/// <summary>
/// Android 프로젝트의 Gradle 파일에 AdMob 의존성을 자동으로 주입.
/// </summary>
public partial class GradleInjectorService : IAdMobService
{
    private static readonly Dictionary<string, string> TestAdUnitIds = new()
    {
        ["banner"] = "ca-app-pub-3940256099942544/6300978111",
        ["interstitial"] = "ca-app-pub-3940256099942544/1033173712",
        ["rewarded"] = "ca-app-pub-3940256099942544/5224354917",
        ["native"] = "ca-app-pub-3940256099942544/2247696110",
    };

    public async Task InjectAsync(
        string projectPath, AdMobConfig config, CancellationToken ct = default)
    {
        string appGradle = FindAppGradle(projectPath);
        File.Copy(appGradle, appGradle + ".bak", overwrite: true);
        await AddDependencyAsync(appGradle, ct);
    }

    private static string FindAppGradle(string projectPath)
    {
        string kts = Path.Combine(projectPath, "app", "build.gradle.kts");
        if (File.Exists(kts)) return kts;

        string groovy = Path.Combine(projectPath, "app", "build.gradle");
        if (File.Exists(groovy)) return groovy;

        throw new FileNotFoundException("app/build.gradle 파일을 찾을 수 없습니다.");
    }

    private static async Task AddDependencyAsync(string gradlePath, CancellationToken ct)
    {
        string content = await File.ReadAllTextAsync(gradlePath, ct);
        const string dependency = "com.google.android.gms:play-services-ads";

        if (content.Contains(dependency))
            return; // 이미 존재

        // dependencies 블록에 추가
        string addition = gradlePath.EndsWith(".kts")
            ? "    implementation(\"com.google.android.gms:play-services-ads:23.0.0\")"
            : "    implementation 'com.google.android.gms:play-services-ads:23.0.0'";

        content = DependenciesBlockRegex().Replace(content, m =>
            m.Value.TrimEnd('}') + "\n" + addition + "\n}", 1);

        await File.WriteAllTextAsync(gradlePath, content, ct);
    }

    public string GetKotlinSnippet(string adType, string unitId) => adType switch
    {
        "banner" => $"""
            val adView = AdView(this)
            adView.adUnitId = "{unitId}"
            adView.setAdSize(AdSize.BANNER)
            binding.adContainer.addView(adView)
            adView.loadAd(AdRequest.Builder().build())
            """,

        "interstitial" => $$"""
            InterstitialAd.load(this, "{{unitId}}", AdRequest.Builder().build(),
                object : InterstitialAdLoadCallback() {
                    override fun onAdLoaded(ad: InterstitialAd) { interstitialAd = ad }
                    override fun onAdFailedToLoad(err: LoadAdError) { interstitialAd = null }
                })
            interstitialAd?.show(this)
            """,

        "rewarded" => $$"""
            RewardedAd.load(this, "{{unitId}}", AdRequest.Builder().build(),
                object : RewardedAdLoadCallback() {
                    override fun onAdLoaded(ad: RewardedAd) {
                        ad.show(this@MainActivity) { reward -> /* 보상 지급 */ }
                    }
                })
            """,

        _ => "// 지원하지 않는 광고 유형"
    };

    public static string GetTestAdUnitId(string adType)
        => TestAdUnitIds.GetValueOrDefault(adType, "");

    [GeneratedRegex(@"dependencies\s*\{[^}]*\}", RegexOptions.Singleline)]
    private static partial Regex DependenciesBlockRegex();
}
