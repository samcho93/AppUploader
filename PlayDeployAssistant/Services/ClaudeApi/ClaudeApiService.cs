using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.ClaudeApi;

/// <summary>
/// Anthropic Claude API (v1/messages) HTTP 클라이언트.
/// Vision 기능으로 스크린샷 이미지를 분석한다.
/// </summary>
public class ClaudeApiService : IClaudeApiService
{
    private readonly HttpClient _http;
    private readonly ClaudeApiSettings _cfg;
    private readonly ILogger<ClaudeApiService> _logger;

    public ClaudeApiService(HttpClient http, IOptions<AppSettings> opts,
        ILogger<ClaudeApiService> logger)
    {
        _http = http;
        _cfg = opts.Value.ClaudeApi;
        _logger = logger;
    }

    public async Task<string> SendAsync(
        string systemPrompt,
        string userText,
        List<string>? imagePaths = null,
        CancellationToken ct = default)
    {
        var contentBlocks = new List<object>();

        if (imagePaths != null)
        {
            foreach (var path in imagePaths)
            {
                byte[] bytes = await File.ReadAllBytesAsync(path, ct);
                string b64 = Convert.ToBase64String(bytes);
                string mediaType = path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                    ? "image/png" : "image/jpeg";
                contentBlocks.Add(new
                {
                    type = "image",
                    source = new { type = "base64", media_type = mediaType, data = b64 }
                });
            }
        }
        contentBlocks.Add(new { type = "text", text = userText });

        var body = new
        {
            model = _cfg.Model,
            max_tokens = _cfg.MaxTokens,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = contentBlocks } }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post,
            "https://api.anthropic.com/v1/messages");
        req.Headers.Add("x-api-key", _cfg.ApiKey);
        req.Headers.Add("anthropic-version", "2023-06-01");
        req.Content = JsonContent.Create(body);

        var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();

        var result = await resp.Content.ReadFromJsonAsync<ClaudeResponse>(cancellationToken: ct);
        return result?.Content?.FirstOrDefault()?.Text ?? string.Empty;
    }
}

public record ClaudeResponse(
    [property: JsonPropertyName("content")] List<ContentBlock> Content);

public record ContentBlock(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("text")] string Text);
