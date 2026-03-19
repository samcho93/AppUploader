using System.Text.Json;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.ClaudeApi;

/// <summary>
/// 스크린샷을 Claude Vision으로 분석하여 Play Store 리스팅 텍스트를 자동 생성.
/// </summary>
public class ScreenshotAnalyzerService
{
    private readonly ClaudeApiService _claude;

    public ScreenshotAnalyzerService(ClaudeApiService claude)
    {
        _claude = claude;
    }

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

        string json = await _claude.SendAsync(SystemPrompt, userText, screenshotPaths, ct);

        // JSON이 마크다운 코드 블록으로 감싸져 있을 수 있으므로 제거
        json = json.Trim();
        if (json.StartsWith("```"))
        {
            int firstNewline = json.IndexOf('\n');
            int lastFence = json.LastIndexOf("```");
            if (firstNewline >= 0 && lastFence > firstNewline)
                json = json[(firstNewline + 1)..lastFence].Trim();
        }

        return JsonSerializer.Deserialize<StoreListing>(json)
               ?? throw new InvalidOperationException("Claude 응답 파싱 실패");
    }
}
