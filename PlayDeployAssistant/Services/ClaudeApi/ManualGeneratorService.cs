using System.IO;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.ClaudeApi;

/// <summary>
/// Claude API를 사용해 앱 스크린샷 기반 사용설명서를 자동 생성.
/// Markdown + DOCX 출력.
/// </summary>
public class ManualGeneratorService
{
    private readonly ClaudeApiService _claude;

    public ManualGeneratorService(ClaudeApiService claude)
    {
        _claude = claude;
    }

    public async Task<ManualResult> GenerateAsync(
        List<string> screenshotPaths, string appName,
        string language = "ko", string outputDir = "./output/manual",
        IProgress<string>? progress = null,
        CancellationToken ct = default)
    {
        progress?.Report("1단계: 기능 목록 추출 중...");
        var features = await ExtractFeaturesAsync(screenshotPaths, appName, language, ct);

        progress?.Report("2단계: 기능별 상세 설명 생성 중...");
        var sections = await GenerateSectionsAsync(features, screenshotPaths, appName, language, ct);

        progress?.Report("3단계: 문서 조합 중...");
        string markdown = AssembleMarkdown(appName, sections);
        Directory.CreateDirectory(outputDir);

        string mdPath = Path.Combine(outputDir, $"{appName}_manual.md");
        string docxPath = Path.Combine(outputDir, $"{appName}_manual.docx");

        await File.WriteAllTextAsync(mdPath, markdown, ct);
        ConvertToDocx(markdown, docxPath, appName);

        progress?.Report("사용설명서 생성 완료!");
        return new ManualResult(mdPath, docxPath);
    }

    private async Task<List<string>> ExtractFeaturesAsync(
        List<string> screenshotPaths, string appName, string language,
        CancellationToken ct)
    {
        string systemPrompt = """
            제공된 스크린샷을 분석하여 앱의 주요 기능 목록을 추출하세요.
            JSON 배열로만 응답하세요 (마크다운 코드 블록 없이):
            ["기능1", "기능2", "기능3"]
            """;

        string userText = $"앱 이름: {appName}\n언어: {language}\n스크린샷에서 기능을 추출해주세요.";
        string json = await _claude.SendAsync(systemPrompt, userText, screenshotPaths, ct);

        json = json.Trim();
        if (json.StartsWith("```"))
        {
            int firstNewline = json.IndexOf('\n');
            int lastFence = json.LastIndexOf("```");
            if (firstNewline >= 0 && lastFence > firstNewline)
                json = json[(firstNewline + 1)..lastFence].Trim();
        }

        return JsonSerializer.Deserialize<List<string>>(json) ?? [];
    }

    private async Task<List<(string Title, string Content)>> GenerateSectionsAsync(
        List<string> features, List<string> screenshotPaths, string appName,
        string language, CancellationToken ct)
    {
        var sections = new List<(string Title, string Content)>();

        string systemPrompt = $"""
            당신은 기술 문서 작성 전문가입니다.
            앱 '{appName}'의 사용설명서 섹션을 작성하세요.
            마크다운 형식으로 작성하되, 헤딩(##)은 포함하지 마세요.
            언어: {language}
            """;

        // 기능별 섹션 생성
        int batchSize = Math.Max(1, screenshotPaths.Count / Math.Max(1, features.Count));
        for (int i = 0; i < features.Count; i++)
        {
            int startIdx = i * batchSize;
            int endIdx = Math.Min(startIdx + batchSize, screenshotPaths.Count);
            var batchPaths = screenshotPaths.Skip(startIdx).Take(endIdx - startIdx).ToList();

            string userText = $"기능: {features[i]}\n이 기능에 대한 상세 사용 방법을 작성하세요.";
            string content = await _claude.SendAsync(systemPrompt, userText,
                batchPaths.Count > 0 ? batchPaths : null, ct);
            sections.Add((features[i], content));
        }

        return sections;
    }

    private static string AssembleMarkdown(string appName,
        List<(string Title, string Content)> sections)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"# {appName} 사용설명서");
        sb.AppendLine();
        sb.AppendLine("## 목차");
        for (int i = 0; i < sections.Count; i++)
            sb.AppendLine($"{i + 1}. [{sections[i].Title}](#{i + 1})");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        for (int i = 0; i < sections.Count; i++)
        {
            sb.AppendLine($"## {i + 1}. {sections[i].Title}");
            sb.AppendLine();
            sb.AppendLine(sections[i].Content);
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static void ConvertToDocx(string markdown, string docxPath, string appName)
    {
        using var doc = WordprocessingDocument.Create(docxPath, WordprocessingDocumentType.Document);
        var mainPart = doc.AddMainDocumentPart();
        mainPart.Document = new Document();
        var body = mainPart.Document.AppendChild(new Body());

        // 제목
        var titlePara = new Paragraph(new Run(new Text($"{appName} 사용설명서")));
        titlePara.ParagraphProperties = new ParagraphProperties(
            new ParagraphStyleId { Val = "Title" });
        body.AppendChild(titlePara);

        // 마크다운 라인별 파싱 → Word 변환
        var lines = markdown.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.TrimEnd();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed == "---")
                continue;

            var para = new Paragraph();

            if (trimmed.StartsWith("## "))
            {
                para.Append(new Run(new Text(trimmed[3..])));
                para.ParagraphProperties = new ParagraphProperties(
                    new ParagraphStyleId { Val = "Heading2" });
            }
            else if (trimmed.StartsWith("# "))
            {
                continue; // 이미 제목으로 처리
            }
            else
            {
                para.Append(new Run(new Text(trimmed)));
            }

            body.AppendChild(para);
        }
    }
}
