namespace PlayDeployAssistant.Services.PlayStore;

/// <summary>
/// Play Store 트랙 관리 유틸리티.
/// </summary>
public static class TrackManagerService
{
    public static readonly string[] AvailableTracks =
        ["internal", "alpha", "beta", "production"];

    public static string GetTrackDisplayName(string track) => track switch
    {
        "internal" => "내부 테스트 (Internal)",
        "alpha" => "비공개 테스트 (Alpha)",
        "beta" => "공개 테스트 (Beta)",
        "production" => "프로덕션 (Production)",
        _ => track
    };
}
