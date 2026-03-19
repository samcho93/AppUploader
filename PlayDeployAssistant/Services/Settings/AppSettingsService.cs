using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.Settings;

/// <summary>
/// appsettings.json 읽기/쓰기 서비스.
/// </summary>
public class AppSettingsService
{
    private readonly string _settingsPath;
    private readonly IOptionsMonitor<AppSettings> _optionsMonitor;

    public AppSettingsService(IOptionsMonitor<AppSettings> optionsMonitor)
    {
        _optionsMonitor = optionsMonitor;
        _settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
    }

    public AppSettings Current => _optionsMonitor.CurrentValue;

    public async Task SaveAsync(AppSettings settings, CancellationToken ct = default)
    {
        var root = new Dictionary<string, object> { ["AppSettings"] = settings };
        var json = JsonSerializer.Serialize(root, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        await File.WriteAllTextAsync(_settingsPath, json, ct);
    }
}
