# Android Google Play 배포 도우미 (Play Deploy Assistant)
## C# WPF Desktop Application

---

## 프로젝트 개요

Android 앱을 Google Play Store에 배포하기 위한 전 과정을 자동화하는 **C# WPF 데스크탑 도구**.  
Claude API (Vision)를 활용하여 스크린샷 분석, 스토어 설명 생성, 사용설명서 자동 작성을 지원한다.

- **플랫폼:** .NET 8 + WPF  
- **아키텍처:** MVVM (CommunityToolkit.Mvvm)  
- **UI 테마:** MaterialDesignInXamlToolkit  

---

## 프로젝트 구조

```
PlayDeployAssistant/
├── PlayDeployAssistant.sln
│
├── PlayDeployAssistant/                  # 메인 WPF 프로젝트
│   ├── App.xaml / App.xaml.cs
│   ├── PlayDeployAssistant.csproj
│   │
│   ├── Views/                            # WPF 뷰 (XAML)
│   │   ├── MainWindow.xaml               # 셸 — NavigationView 레이아웃
│   │   ├── Pages/
│   │   │   ├── DashboardPage.xaml        # 전체 파이프라인 진행 상황
│   │   │   ├── BuildPage.xaml            # APK/AAB 빌드 설정 및 실행
│   │   │   ├── CapturePage.xaml          # ADB 스크린샷 캡처
│   │   │   ├── DescribePage.xaml         # Claude API 설명 생성
│   │   │   ├── ManualPage.xaml           # 사용설명서 생성
│   │   │   ├── AdMobPage.xaml            # AdMob 광고 설정
│   │   │   ├── UploadPage.xaml           # Play Store 업로드
│   │   │   └── SettingsPage.xaml         # 전역 설정
│   │   └── Dialogs/
│   │       ├── KeystoreDialog.xaml       # Keystore 설정
│   │       └── ScreenshotPreviewDialog.xaml
│   │
│   ├── ViewModels/                       # MVVM ViewModel
│   │   ├── MainWindowViewModel.cs
│   │   ├── Pages/
│   │   │   ├── DashboardViewModel.cs
│   │   │   ├── BuildViewModel.cs
│   │   │   ├── CaptureViewModel.cs
│   │   │   ├── DescribeViewModel.cs
│   │   │   ├── ManualViewModel.cs
│   │   │   ├── AdMobViewModel.cs
│   │   │   ├── UploadViewModel.cs
│   │   │   └── SettingsViewModel.cs
│   │   └── Dialogs/
│   │       └── KeystoreDialogViewModel.cs
│   │
│   ├── Models/                           # 도메인 모델
│   │   ├── AppProject.cs                 # Android 프로젝트 정보
│   │   ├── BuildConfig.cs                # 빌드 설정
│   │   ├── KeystoreConfig.cs             # 서명 키 설정
│   │   ├── StoreListing.cs               # Play Store 리스팅 데이터
│   │   ├── AdMobConfig.cs                # AdMob 광고 설정
│   │   └── PipelineStep.cs               # 파이프라인 단계 상태
│   │
│   ├── Services/                         # 비즈니스 로직 서비스
│   │   ├── Builder/
│   │   │   ├── IGradleBuilder.cs
│   │   │   ├── GradleBuilderService.cs   # Gradle 빌드 실행
│   │   │   └── ApkSignerService.cs       # APK 서명
│   │   ├── Capture/
│   │   │   ├── IAdbService.cs
│   │   │   ├── AdbService.cs             # ADB 명령 실행
│   │   │   ├── EmulatorService.cs        # 에뮬레이터 제어
│   │   │   └── ScreenshotResizerService.cs
│   │   ├── ClaudeApi/
│   │   │   ├── IClaudeApiService.cs
│   │   │   ├── ClaudeApiService.cs       # Claude API HTTP 클라이언트
│   │   │   ├── ScreenshotAnalyzerService.cs
│   │   │   ├── DescriptionWriterService.cs
│   │   │   └── ManualGeneratorService.cs
│   │   ├── AdMob/
│   │   │   ├── IAdMobService.cs
│   │   │   ├── GradleInjectorService.cs  # build.gradle 수정
│   │   │   └── ManifestInjectorService.cs
│   │   ├── PlayStore/
│   │   │   ├── IPlayStoreService.cs
│   │   │   ├── PlayStoreApiService.cs    # Google Play Developer API
│   │   │   └── TrackManagerService.cs
│   │   └── Settings/
│   │       └── AppSettingsService.cs     # appsettings.json 읽기/쓰기
│   │
│   ├── Infrastructure/
│   │   ├── ProcessRunner.cs              # System.Diagnostics.Process 래퍼
│   │   ├── HttpClientFactory.cs
│   │   └── DependencyInjection.cs        # Microsoft.Extensions.DI 설정
│   │
│   ├── Converters/                       # XAML ValueConverter
│   │   ├── BoolToVisibilityConverter.cs
│   │   ├── StepStatusToColorConverter.cs
│   │   └── FileSizeConverter.cs
│   │
│   ├── Resources/
│   │   ├── Styles/
│   │   │   ├── App.Styles.xaml
│   │   │   └── Pipeline.Styles.xaml
│   │   └── Icons/
│   │
│   └── appsettings.json                  # 전역 설정 파일
│
└── PlayDeployAssistant.Tests/            # 단위 테스트
    ├── Services/
    │   ├── GradleBuilderServiceTests.cs
    │   ├── AdbServiceTests.cs
    │   └── ClaudeApiServiceTests.cs
    └── PlayDeployAssistant.Tests.csproj
```

---

## NuGet 패키지 의존성

```xml
<!-- PlayDeployAssistant.csproj -->
<ItemGroup>
  <!-- MVVM -->
  <PackageReference Include="CommunityToolkit.Mvvm" Version="8.*" />

  <!-- UI -->
  <PackageReference Include="MaterialDesignThemes" Version="5.*" />

  <!-- HTTP / JSON -->
  <PackageReference Include="System.Net.Http.Json" Version="8.*" />

  <!-- 이미지 처리 -->
  <PackageReference Include="SixLabors.ImageSharp" Version="3.*" />

  <!-- Word 문서 생성 -->
  <PackageReference Include="DocumentFormat.OpenXml" Version="3.*" />

  <!-- Google Play Developer API -->
  <PackageReference Include="Google.Apis.AndroidPublisher.v3" Version="1.*" />

  <!-- 설정 -->
  <PackageReference Include="Microsoft.Extensions.Hosting" Version="8.*" />
  <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.*" />
  <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="8.*" />

  <!-- 다이얼로그 -->
  <PackageReference Include="Ookii.Dialogs.Wpf" Version="5.*" />
</ItemGroup>
```

---

## appsettings.json 구조

```json
{
  "AppSettings": {
    "OutputBaseDir": "",
    "Language": "ko",

    "Build": {
      "GradleTaskRelease": "assembleRelease",
      "KeystorePath": "",
      "KeyAlias": "",
      "OutputDir": ""
    },

    "Capture": {
      "DeviceSerial": "",
      "ScreenshotCount": 8,
      "Formats": [ "phone_portrait", "tablet_landscape" ]
    },

    "ClaudeApi": {
      "ApiKey": "",
      "Model": "claude-opus-4-5-20251101",
      "MaxTokens": 4096,
      "DescriptionLanguage": "ko"
    },

    "AdMob": {
      "AppId": "",
      "TestMode": true,
      "AdUnits": []
    },

    "PlayStore": {
      "ServiceAccountJsonPath": "",
      "PackageName": "",
      "DefaultTrack": "internal"
    }
  }
}
```

---

## 핵심 서비스 구현 가이드

### 1. `Infrastructure/ProcessRunner.cs` — 외부 프로세스 공통 실행기

```csharp
/// <summary>
/// Gradle, ADB, apksigner 등 외부 프로세스를 비동기로 실행하고
/// stdout/stderr 스트림을 실시간 콜백으로 반환하는 공통 유틸.
/// </summary>
public sealed class ProcessRunner
{
    /// <summary>외부 프로세스 실행 (실시간 로그 스트리밍)</summary>
    /// <param name="fileName">실행 파일 경로 (예: gradlew.bat, adb)</param>
    /// <param name="arguments">인자 문자열</param>
    /// <param name="workingDir">작업 디렉터리</param>
    /// <param name="onOutput">stdout 라인 수신 콜백</param>
    /// <param name="onError">stderr 라인 수신 콜백</param>
    /// <returns>프로세스 종료 코드</returns>
    public async Task<int> RunAsync(
        string fileName,
        string arguments,
        string workingDir,
        Action<string>? onOutput = null,
        Action<string>? onError = null,
        CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName               = fileName,
            Arguments              = arguments,
            WorkingDirectory       = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
        };

        using var process = new Process { StartInfo = psi };
        process.OutputDataReceived += (_, e) => { if (e.Data != null) onOutput?.Invoke(e.Data); };
        process.ErrorDataReceived  += (_, e) => { if (e.Data != null) onError?.Invoke(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(ct);
        return process.ExitCode;
    }
}
```

---

### 2. `Services/Builder/GradleBuilderService.cs` — APK/AAB 빌드

```csharp
/// <summary>
/// Android 프로젝트를 Gradle로 빌드하고 APK/AAB를 서명하는 서비스.
///
/// 흐름:
///   1. 프로젝트 루트의 gradlew.bat (Windows) 실행
///   2. assembleRelease → APK 또는 bundleRelease → AAB
///   3. apksigner로 V2 서명 적용
///   4. 결과물을 OutputDir로 복사
///
/// Windows 주의: gradlew.bat 사용, 경로에 공백 있으면 따옴표 처리
/// 결과물 위치: app/build/outputs/apk/release/*.apk
/// </summary>
public class GradleBuilderService(ProcessRunner runner, ILogger<GradleBuilderService> logger)
{
    public async Task<BuildResult> BuildAsync(
        string projectPath,
        BuildConfig config,
        IProgress<string> progress,
        CancellationToken ct = default)
    {
        // Windows: gradlew.bat / Linux·Mac: ./gradlew
        string gradlew = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? Path.Combine(projectPath, "gradlew.bat")
            : Path.Combine(projectPath, "gradlew");

        int exitCode = await runner.RunAsync(
            gradlew, config.GradleTask,
            workingDir: projectPath,
            onOutput: line => progress.Report(line),
            onError:  line => logger.LogWarning(line),
            ct: ct);

        if (exitCode != 0)
            return BuildResult.Failed($"Gradle 빌드 실패 (exit {exitCode})");

        // 빌드 결과물 탐색: app/build/outputs/apk/release/*.apk
        string? apkPath = FindBuildOutput(projectPath, config.GradleTask);
        return BuildResult.Success(apkPath);
    }

    public async Task<string> SignApkAsync(
        string apkPath, KeystoreConfig ks, CancellationToken ct = default)
    {
        // apksigner sign --ks {keystore} --ks-key-alias {alias} {apk}
        string apksigner = Path.Combine(
            Environment.GetEnvironmentVariable("ANDROID_HOME")!,
            "build-tools", GetLatestBuildToolsVersion(), "apksigner");

        string args = $"sign --ks \"{ks.Path}\" --ks-key-alias {ks.Alias} " +
                      $"--ks-pass pass:{ks.StorePassword} " +
                      $"--key-pass pass:{ks.KeyPassword} \"{apkPath}\"";

        await runner.RunAsync(apksigner, args, Path.GetDirectoryName(apkPath)!, ct: ct);
        return apkPath;
    }
}
```

---

### 3. `Services/Capture/AdbService.cs` — ADB 스크린샷 캡처

```csharp
/// <summary>
/// ADB를 사용해 연결된 Android 디바이스/에뮬레이터를 제어하는 서비스.
///
/// 주요 기능:
/// - 연결된 디바이스 목록 조회 (adb devices)
/// - APK 설치 및 앱 실행 (adb install / am start)
/// - 스크린샷 캡처 (screencap → pull → 로컬 저장)
/// - Play Store 규격 이미지 리사이즈 (ImageSharp 사용)
///
/// ADB 경로: $ANDROID_HOME/platform-tools/adb.exe (Windows)
/// </summary>
public class AdbService(ProcessRunner runner)
{
    private string AdbPath => Path.Combine(
        Environment.GetEnvironmentVariable("ANDROID_HOME")!,
        "platform-tools", "adb.exe");

    /// <summary>연결된 디바이스 시리얼 목록 반환</summary>
    public async Task<List<string>> GetDevicesAsync(CancellationToken ct = default)
    {
        var lines = new List<string>();
        await runner.RunAsync(AdbPath, "devices", ".", onOutput: lines.Add, ct: ct);
        // "List of devices attached" 헤더 제거, "offline" 디바이스 제외
        return lines
            .Skip(1)
            .Where(l => l.Contains("\tdevice"))
            .Select(l => l.Split('\t')[0].Trim())
            .ToList();
    }

    /// <summary>APK 설치</summary>
    public Task InstallApkAsync(string apkPath, string? serial = null, CancellationToken ct = default)
    {
        string serialFlag = serial != null ? $"-s {serial} " : "";
        return runner.RunAsync(AdbPath, $"{serialFlag}install -r \"{apkPath}\"", ".", ct: ct);
    }

    /// <summary>앱 실행 (am start)</summary>
    public Task LaunchAppAsync(string packageName, string activityName,
        string? serial = null, CancellationToken ct = default)
    {
        string serialFlag = serial != null ? $"-s {serial} " : "";
        return runner.RunAsync(AdbPath,
            $"{serialFlag}shell am start -n {packageName}/{activityName}", ".", ct: ct);
    }

    /// <summary>
    /// 대화형 스크린샷 캡처.
    /// WPF UI에서 "캡처" 버튼을 누를 때마다 호출한다.
    /// </summary>
    public async Task<string> CaptureOnceAsync(
        string outputDir, int index, string? serial = null, CancellationToken ct = default)
    {
        string serialFlag = serial != null ? $"-s {serial} " : "";
        string devicePath = $"/sdcard/ss_{index:D2}.png";
        string localPath  = Path.Combine(outputDir, $"screenshot_{index:D2}.png");

        // 디바이스에서 캡처
        await runner.RunAsync(AdbPath,
            $"{serialFlag}shell screencap -p {devicePath}", ".", ct: ct);

        // 로컬로 가져오기
        await runner.RunAsync(AdbPath,
            $"{serialFlag}pull {devicePath} \"{localPath}\"", ".", ct: ct);

        return localPath;
    }

    /// <summary>Play Store 규격으로 이미지 리사이즈 (ImageSharp)</summary>
    public static readonly Dictionary<string, (int w, int h)> PlayStoreSizes = new()
    {
        ["phone_portrait"]      = (1080, 1920),
        ["phone_landscape"]     = (1920, 1080),
        ["tablet_7_portrait"]   = (1200, 1920),
        ["tablet_10_landscape"] = (1920, 1200),
    };
}
```

---

### 4. `Services/ClaudeApi/ClaudeApiService.cs` — Claude API HTTP 클라이언트

```csharp
/// <summary>
/// Anthropic Claude API (v1/messages)를 직접 HttpClient로 호출하는 서비스.
/// Vision 기능을 사용해 스크린샷 이미지를 분석한다.
///
/// 엔드포인트: POST https://api.anthropic.com/v1/messages
/// 필수 헤더:
///   x-api-key: {ApiKey}
///   anthropic-version: 2023-06-01
///   content-type: application/json
///
/// 이미지 전송: base64 인코딩 후 content 배열에 image 블록으로 포함
/// </summary>
public class ClaudeApiService(HttpClient http, IOptions<AppSettings> opts,
    ILogger<ClaudeApiService> logger)
{
    private readonly ClaudeApiSettings _cfg = opts.Value.ClaudeApi;

    /// <summary>텍스트 + 이미지를 Claude에 전송하고 응답 텍스트 반환</summary>
    public async Task<string> SendAsync(
        string systemPrompt,
        string userText,
        List<string>? imagePaths = null,
        CancellationToken ct = default)
    {
        var contentBlocks = new List<object>();

        // 이미지 블록 추가 (base64 인코딩, 1MB 이하 압축 권장)
        if (imagePaths != null)
        {
            foreach (var path in imagePaths)
            {
                byte[] bytes = await File.ReadAllBytesAsync(path, ct);
                string b64   = Convert.ToBase64String(bytes);
                contentBlocks.Add(new
                {
                    type   = "image",
                    source = new { type = "base64", media_type = "image/png", data = b64 }
                });
            }
        }
        contentBlocks.Add(new { type = "text", text = userText });

        var body = new
        {
            model      = _cfg.Model,
            max_tokens = _cfg.MaxTokens,
            system     = systemPrompt,
            messages   = new[] { new { role = "user", content = contentBlocks } }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post,
            "https://api.anthropic.com/v1/messages");
        req.Headers.Add("x-api-key", _cfg.ApiKey);
        req.Headers.Add("anthropic-version", "2023-06-01");
        req.Content = JsonContent.Create(body);

        var resp = await http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();

        var result = await resp.Content.ReadFromJsonAsync<ClaudeResponse>(ct: ct);
        return result?.Content?.FirstOrDefault()?.Text ?? string.Empty;
    }
}

// 응답 역직렬화 레코드
public record ClaudeResponse(
    [property: JsonPropertyName("content")] List<ContentBlock> Content);
public record ContentBlock(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("text")] string Text);
```

---

### 5. `Services/ClaudeApi/ScreenshotAnalyzerService.cs` — 스토어 리스팅 생성

```csharp
/// <summary>
/// 스크린샷 이미지를 Claude Vision으로 분석하여
/// Google Play Store 리스팅에 필요한 텍스트를 자동 생성.
///
/// 생성 항목: 단문 설명(80자), 장문 설명(4000자), 업데이트 내용, 카테고리, 키워드
/// 응답 형식: 순수 JSON (마크다운 블록 없이) → StoreListing 모델로 역직렬화
/// </summary>
public class ScreenshotAnalyzerService(ClaudeApiService claude)
{
    private const string SystemPrompt = """
        당신은 Google Play Store 앱 마케팅 전문가입니다.
        제공된 스크린샷들을 분석하여 Play Store 리스팅 텍스트를 생성하세요.
        마크다운 코드 블록 없이 순수 JSON 형식으로만 응답하세요:
        {
          "short_description": "80자 이내",
          "full_description":  "4000자 이내",
          "whats_new":         "500자 이내",
          "category":          "앱 카테고리",
          "keywords":          ["키워드1", "키워드2"]
        }
        """;

    public async Task<StoreListing> AnalyzeAsync(
        List<string> screenshotPaths, string appName,
        string language = "ko", CancellationToken ct = default)
    {
        string userText = $"앱 이름: {appName}\n언어: {language}\n" +
                          "스크린샷을 분석해서 Play Store 리스팅 JSON을 생성해주세요.";

        string json = await claude.SendAsync(SystemPrompt, userText, screenshotPaths, ct);
        return JsonSerializer.Deserialize<StoreListing>(json)
               ?? throw new InvalidOperationException("Claude 응답 파싱 실패");
    }
}
```

---

### 6. `Services/ClaudeApi/ManualGeneratorService.cs` — 사용설명서 생성

```csharp
/// <summary>
/// Claude API를 사용해 앱 스크린샷 기반 사용설명서를 자동 생성.
///
/// 출력 형식:
/// - Markdown (.md)   — GitHub / Notion 게시용
/// - DOCX (.docx)     — DocumentFormat.OpenXml (Word 호환)
///
/// 사용설명서 구조:
///   1. 앱 소개
///   2. 시작하기 (설치 / 첫 실행)
///   3. 주요 기능별 사용법 (스크린샷 순서대로)
///   4. 설정 안내
///   5. FAQ
///   6. 문의 / 지원
///
/// 생성 전략 (3단계):
///   1단계: 전체 스크린샷 → 기능 목록 추출 (JSON)
///   2단계: 기능별 2~3장씩 묶어 상세 설명 생성
///   3단계: 결과 취합 → Markdown 조합 → DOCX 변환
/// </summary>
public class ManualGeneratorService(ClaudeApiService claude)
{
    public async Task<ManualResult> GenerateAsync(
        List<string> screenshotPaths, string appName,
        string language = "ko", string outputDir = "./output/manual",
        CancellationToken ct = default)
    {
        // 1단계: 기능 목록 추출
        var features = await ExtractFeaturesAsync(screenshotPaths, appName, language, ct);

        // 2단계: 기능별 상세 설명
        var sections = await GenerateSectionsAsync(features, screenshotPaths, appName, language, ct);

        // 3단계: Markdown 조합 + DOCX 변환
        string markdown = AssembleMarkdown(appName, sections);
        Directory.CreateDirectory(outputDir);

        string mdPath   = Path.Combine(outputDir, $"{appName}_manual.md");
        string docxPath = Path.Combine(outputDir, $"{appName}_manual.docx");

        await File.WriteAllTextAsync(mdPath, markdown, ct);
        ConvertToDocx(markdown, docxPath, appName);  // DocumentFormat.OpenXml 사용

        return new ManualResult(mdPath, docxPath);
    }

    private void ConvertToDocx(string markdown, string docxPath, string appName)
    {
        // DocumentFormat.OpenXml으로 DOCX 생성
        // 마크다운 헤딩(#, ##) → Word 스타일 (Heading1, Heading2)
        // 이미지 참조 → 실제 이미지 삽입
        // 리스트, 테이블 → Word ListParagraph / Table 스타일
        using var doc = WordprocessingDocument.Create(
            docxPath, WordprocessingDocumentType.Document);
        // ... OpenXml 문서 생성 로직
    }
}
```

---

### 7. `Services/AdMob/GradleInjectorService.cs` — AdMob 자동 설정

```csharp
/// <summary>
/// Android 프로젝트의 Gradle 파일과 AndroidManifest.xml에
/// AdMob 관련 설정을 자동으로 주입하는 서비스.
///
/// 수행 작업:
/// 1. app/build.gradle에 의존성 추가:
///      implementation("com.google.android.gms:play-services-ads:23.0.0")
/// 2. project/build.gradle에 Google Services 플러그인 추가
/// 3. AndroidManifest.xml에 App ID 메타데이터 주입:
///      <meta-data android:name="com.google.android.gms.ads.APPLICATION_ID"
///                 android:value="ca-app-pub-xxx~xxx"/>
/// 4. 광고 유형별 Kotlin 코드 스니펫 반환 (WPF TextBox에 출력)
///
/// 안전장치:
/// - 수정 전 원본 파일을 .bak으로 백업
/// - 이미 의존성이 있으면 중복 추가 방지
/// - Kotlin DSL (.kts) / Groovy DSL (.gradle) 자동 감지
/// </summary>
public class GradleInjectorService
{
    private static readonly Dictionary<string, string> TestAdUnitIds = new()
    {
        ["banner"]       = "ca-app-pub-3940256099942544/6300978111",
        ["interstitial"] = "ca-app-pub-3940256099942544/1033173712",
        ["rewarded"]     = "ca-app-pub-3940256099942544/5224354917",
        ["native"]       = "ca-app-pub-3940256099942544/2247696110",
    };

    public async Task InjectAsync(
        string projectPath, AdMobConfig config, CancellationToken ct = default)
    {
        string appGradle = FindAppGradle(projectPath);  // .gradle or .gradle.kts
        File.Copy(appGradle, appGradle + ".bak", overwrite: true);
        await AddDependencyAsync(appGradle, config, ct);

        string manifest = Path.Combine(
            projectPath, "app", "src", "main", "AndroidManifest.xml");
        File.Copy(manifest, manifest + ".bak", overwrite: true);
        await InjectManifestMetadataAsync(manifest, config.AppId, ct);
    }

    /// <summary>광고 유형별 Kotlin 코드 스니펫 반환</summary>
    public string GetKotlinSnippet(string adType, string unitId) => adType switch
    {
        "banner" => $"""
            val adView = AdView(this)
            adView.adUnitId = "{unitId}"
            adView.setAdSize(AdSize.BANNER)
            binding.adContainer.addView(adView)
            adView.loadAd(AdRequest.Builder().build())
            """,

        "interstitial" => $"""
            InterstitialAd.load(this, "{unitId}", AdRequest.Builder().build(),
                object : InterstitialAdLoadCallback() {{
                    override fun onAdLoaded(ad: InterstitialAd) {{ interstitialAd = ad }}
                    override fun onAdFailedToLoad(err: LoadAdError) {{ interstitialAd = null }}
                }})
            interstitialAd?.show(this)
            """,

        "rewarded" => $"""
            RewardedAd.load(this, "{unitId}", AdRequest.Builder().build(),
                object : RewardedAdLoadCallback() {{
                    override fun onAdLoaded(ad: RewardedAd) {{
                        ad.show(this@MainActivity) {{ reward -> /* 보상 지급 */ }}
                    }}
                }})
            """,

        _ => "// 지원하지 않는 광고 유형"
    };
}
```

---

### 8. `Services/PlayStore/PlayStoreApiService.cs` — Play Store 업로드

```csharp
/// <summary>
/// Google Play Developer API v3를 사용해 APK와 스토어 리스팅을 업로드.
///
/// 사전 준비:
/// - Google Play Console > 설정 > API 액세스 > 서비스 계정 생성 (JSON 키 다운로드)
/// - Play Console에서 서비스 계정에 "릴리즈 관리자" 이상 권한 부여
/// - 첫 APK는 Play Console에서 수동 업로드 필요 (이후 API 활성화)
///
/// 업로드 흐름 (6단계):
///   1. edits.insert()           → Edit ID 획득
///   2. edits.apks.upload()      → APK 업로드
///   3. edits.tracks.update()    → 트랙 설정 (internal/alpha/beta/production)
///   4. edits.listings.update()  → 스토어 리스팅 텍스트 업로드
///   5. edits.images.upload()    → 스크린샷 업로드
///   6. edits.commit()           → 최종 커밋
/// </summary>
public class PlayStoreApiService
{
    private readonly AndroidPublisherService _publisher;
    private readonly string _packageName;

    public PlayStoreApiService(PlayStoreSettings settings)
    {
        var credential = GoogleCredential
            .FromFile(settings.ServiceAccountJsonPath)
            .CreateScoped(AndroidPublisherService.Scope.Androidpublisher);

        _publisher   = new AndroidPublisherService(
            new BaseClientService.Initializer { HttpClientInitializer = credential });
        _packageName = settings.PackageName;
    }

    public async Task UploadReleaseAsync(
        string apkPath, StoreListing listing, List<string> screenshotPaths,
        string track = "internal", string language = "ko-KR",
        IProgress<string>? progress = null, CancellationToken ct = default)
    {
        progress?.Report("Edit 생성 중...");
        var edit   = await _publisher.Edits.Insert(null, _packageName).ExecuteAsync(ct);
        string editId = edit.Id;

        progress?.Report("APK 업로드 중...");
        await UploadApkAsync(editId, apkPath, ct);

        progress?.Report($"트랙 설정: {track}");
        await SetTrackAsync(editId, track, ct);

        progress?.Report("리스팅 텍스트 업로드 중...");
        await UploadListingAsync(editId, listing, language, ct);

        progress?.Report("스크린샷 업로드 중...");
        await UploadScreenshotsAsync(editId, screenshotPaths, language, ct);

        progress?.Report("커밋 중...");
        await _publisher.Edits.Commit(_packageName, editId).ExecuteAsync(ct);
        progress?.Report("✅ Play Store 업로드 완료!");
    }
}
```

---

### 9. `ViewModels/Pages/CaptureViewModel.cs` — MVVM 패턴 예시

```csharp
/// <summary>
/// CapturePage의 ViewModel.
/// CommunityToolkit.Mvvm의 [ObservableProperty], [RelayCommand] 소스 생성기 사용.
/// </summary>
public partial class CaptureViewModel : ObservableObject
{
    private readonly AdbService _adb;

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
        int index = Screenshots.Count + 1;
        string path = await _adb.CaptureOnceAsync(
            App.Settings.OutputDir, index, SelectedDevice, ct);

        // UI 스레드에서 컬렉션 업데이트
        App.Current.Dispatcher.Invoke(() =>
            Screenshots.Add(new ScreenshotItem(index, path)));

        StatusMessage = $"스크린샷 {index}장 캡처 완료";
        IsCapturing = false;
    }

    private bool CanCapture() => SelectedDevice != null && !IsCapturing;
}
```

---

## DI 컨테이너 설정 (`Infrastructure/DependencyInjection.cs`)

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddPlayDeployServices(
        this IServiceCollection services, IConfiguration config)
    {
        services.Configure<AppSettings>(config.GetSection("AppSettings"));

        // Infrastructure
        services.AddSingleton<ProcessRunner>();
        services.AddHttpClient<ClaudeApiService>();

        // Services
        services.AddSingleton<GradleBuilderService>();
        services.AddSingleton<ApkSignerService>();
        services.AddSingleton<AdbService>();
        services.AddSingleton<EmulatorService>();
        services.AddSingleton<ScreenshotResizerService>();
        services.AddSingleton<ClaudeApiService>();
        services.AddSingleton<ScreenshotAnalyzerService>();
        services.AddSingleton<ManualGeneratorService>();
        services.AddSingleton<GradleInjectorService>();
        services.AddSingleton<ManifestInjectorService>();
        services.AddSingleton<PlayStoreApiService>();
        services.AddSingleton<AppSettingsService>();

        // ViewModels (Transient: 페이지 이동마다 새 인스턴스)
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<BuildViewModel>();
        services.AddTransient<CaptureViewModel>();
        services.AddTransient<DescribeViewModel>();
        services.AddTransient<ManualViewModel>();
        services.AddTransient<AdMobViewModel>();
        services.AddTransient<UploadViewModel>();
        services.AddTransient<SettingsViewModel>();

        return services;
    }
}
```

---

## 전체 파이프라인 흐름

```
[MainWindow — 좌측 탭 네비게이션]
    │
    ├─ [1. Build 탭]
    │       GradleBuilderService.BuildAsync()     → gradlew.bat assembleRelease
    │       ApkSignerService.SignApkAsync()        → apksigner
    │       → output/apk/app-release.apk
    │
    ├─ [2. Capture 탭]
    │       AdbService.GetDevicesAsync()           ← 디바이스 드롭다운
    │       AdbService.InstallApkAsync()
    │       AdbService.LaunchAppAsync()
    │       AdbService.CaptureOnceAsync() × N      ← "캡처" 버튼 클릭마다
    │       ScreenshotResizerService.ResizeAll()
    │       → output/screenshots/*.png (Play Store 규격)
    │
    ├─ [3. Describe 탭]  ← Claude API Vision
    │       ScreenshotAnalyzerService.AnalyzeAsync()
    │       → StoreListing (단문/장문 설명, 카테고리, 키워드)
    │       → output/store_listing/listing.json
    │
    ├─ [4. Manual 탭]    ← Claude API Vision
    │       ManualGeneratorService.GenerateAsync()
    │       → output/manual/앱이름_manual.md
    │       → output/manual/앱이름_manual.docx
    │
    ├─ [5. AdMob 탭]
    │       GradleInjectorService.InjectAsync()    ← build.gradle 수정
    │       ManifestInjectorService.InjectAsync()  ← AndroidManifest.xml 수정
    │       → Kotlin 코드 스니펫 TextBox에 표시
    │
    └─ [6. Upload 탭]
            PlayStoreApiService.UploadReleaseAsync()
            → 트랙 선택: internal / alpha / beta / production
```

---

## Play Store 스크린샷 규격

| 디바이스 | 해상도 | 장수 | 최대 크기 |
|----------|--------|------|----------|
| 휴대폰 | 1080×1920 (9:16) | 2~8장 | 8MB/장 |
| 7인치 태블릿 | 1200×1920 | 1~8장 | 8MB/장 |
| 10인치 태블릿 | 1920×1200 | 1~8장 | 8MB/장 |
| 형식 | PNG 또는 JPEG | | |

---

## Play Store 리스팅 텍스트 규격

| 항목 | 글자 수 제한 |
|------|-------------|
| 앱 이름 | 30자 이내 |
| 단문 설명 | 80자 이내 |
| 장문 설명 | 4,000자 이내 |
| 업데이트 내용 | 500자 이내 |

---

## 개발 우선순위

| 단계 | 구성요소 | 상태 |
|------|----------|------|
| 1 | `ProcessRunner` + `AppSettingsService` + DI 설정 | 🔲 |
| 2 | `GradleBuilderService` + `ApkSignerService` | 🔲 |
| 3 | `AdbService` + `ScreenshotResizerService` | 🔲 |
| 4 | `ClaudeApiService` (HttpClient 기반) | 🔲 |
| 5 | `ScreenshotAnalyzerService` + `DescriptionWriterService` | 🔲 |
| 6 | `ManualGeneratorService` (MD + DOCX) | 🔲 |
| 7 | `GradleInjectorService` + `ManifestInjectorService` | 🔲 |
| 8 | `PlayStoreApiService` | 🔲 |
| 9 | WPF Views + ViewModels 연결 (MaterialDesign) | 🔲 |

---

## 알려진 제약 및 주의사항

### Gradle 빌드
- Windows 환경에서는 반드시 `gradlew.bat` 사용
- 경로에 공백이 있으면 큰따옴표로 감싸기
- 환경 변수 `ANDROID_HOME`, `JAVA_HOME` 사전 설정 필수
- Keystore 없이는 release 빌드 불가 — `keytool` 명령으로 사전 생성

### ADB 캡처
- DRM 보호 화면은 ADB 캡처 시 검은 화면 → 수동 캡처 안내 필요
- 에뮬레이터: Android Studio AVD Manager로 사전 생성
- 실기기: USB 디버깅 활성화 + Windows 드라이버 설치
- `Dispatcher.Invoke()` 사용: ADB 콜백은 백그라운드 스레드에서 발생

### Claude API (Vision)
- 이미지 1장 권장 크기: 1MB 이하 (ImageSharp로 압축 후 전송)
- 한 번에 최대 20장 전송 권장 (토큰 한도 고려)
- API 키는 `appsettings.json` 또는 환경 변수 `ANTHROPIC_API_KEY`로 관리
- Git에 API 키 절대 커밋 금지 → `.gitignore`에 `appsettings.json` 추가

### Google Play Developer API
- 서비스 계정 JSON 키 파일 → `.gitignore`에 추가 필수
- 첫 APK는 Play Console 수동 업로드 후 API 사용 가능
- 할당량: 200,000 요청/일

### AdMob
- 개발 중에는 반드시 테스트 광고 ID 사용 (실제 ID 사용 시 계정 정지 위험)
- GDPR 대응: UMP (User Messaging Platform) SDK 별도 적용 필요
- `google-services.json` → `app/` 폴더에 추가 필수
- WPF에서 Kotlin 스니펫 출력 시 `AvalonEdit` 사용 권장 (구문 강조)

### WPF / MVVM
- 백그라운드 작업 결과는 항상 `Application.Current.Dispatcher.Invoke()`로 UI 업데이트
- `CancellationToken` 전파: 모든 비동기 서비스 메서드에 `ct` 파라미터 포함
- `IProgress<string>` 패턴으로 빌드/업로드 진행 상황 실시간 표시
