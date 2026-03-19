namespace PlayDeployAssistant.Services.ClaudeApi;

/// <summary>
/// Claude API를 사용하여 앱 설명 텍스트를 다국어로 생성하는 서비스.
/// </summary>
public class DescriptionWriterService
{
    private readonly ClaudeApiService _claude;

    public DescriptionWriterService(ClaudeApiService claude)
    {
        _claude = claude;
    }

    public async Task<string> TranslateDescriptionAsync(
        string description, string targetLanguage, CancellationToken ct = default)
    {
        string systemPrompt = $"""
            당신은 전문 앱 마케팅 번역가입니다.
            제공된 앱 설명을 {targetLanguage} 언어로 자연스럽게 번역하세요.
            원문의 마케팅 톤과 핵심 키워드를 유지하세요.
            번역된 텍스트만 반환하세요.
            """;

        return await _claude.SendAsync(systemPrompt, description, ct: ct);
    }

    public async Task<string> ImproveDescriptionAsync(
        string description, CancellationToken ct = default)
    {
        string systemPrompt = """
            당신은 Google Play Store ASO(App Store Optimization) 전문가입니다.
            제공된 앱 설명을 더 매력적이고 SEO에 최적화된 형태로 개선하세요.
            글자 수 제한을 지키세요 (장문 설명: 4000자 이내).
            개선된 텍스트만 반환하세요.
            """;

        return await _claude.SendAsync(systemPrompt, description, ct: ct);
    }
}
