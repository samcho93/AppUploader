using System.IO;
using System.Xml.Linq;

namespace PlayDeployAssistant.Services.AdMob;

/// <summary>
/// AndroidManifest.xml에 AdMob App ID 메타데이터를 주입하는 서비스.
/// </summary>
public class ManifestInjectorService
{
    public async Task InjectAsync(string projectPath, string appId, CancellationToken ct = default)
    {
        string manifestPath = Path.Combine(
            projectPath, "app", "src", "main", "AndroidManifest.xml");

        if (!File.Exists(manifestPath))
            throw new FileNotFoundException("AndroidManifest.xml을 찾을 수 없습니다.", manifestPath);

        File.Copy(manifestPath, manifestPath + ".bak", overwrite: true);

        string content = await File.ReadAllTextAsync(manifestPath, ct);

        // 이미 AdMob 메타데이터가 있으면 업데이트
        if (content.Contains("com.google.android.gms.ads.APPLICATION_ID"))
        {
            var doc = XDocument.Parse(content);
            XNamespace android = "http://schemas.android.com/apk/res/android";
            var meta = doc.Descendants("meta-data")
                .FirstOrDefault(e => e.Attribute(android + "name")?.Value ==
                    "com.google.android.gms.ads.APPLICATION_ID");
            if (meta != null)
            {
                meta.SetAttributeValue(android + "value", appId);
                await File.WriteAllTextAsync(manifestPath, doc.ToString(), ct);
            }
            return;
        }

        // 새로 삽입: </application> 태그 앞에 추가
        string metaData = $"""
                <meta-data
                    android:name="com.google.android.gms.ads.APPLICATION_ID"
                    android:value="{appId}"/>
            """;

        content = content.Replace("</application>", metaData + "\n    </application>");
        await File.WriteAllTextAsync(manifestPath, content, ct);
    }
}
