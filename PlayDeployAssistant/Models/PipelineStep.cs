namespace PlayDeployAssistant.Models;

public enum StepStatus
{
    NotStarted,
    InProgress,
    Completed,
    Failed,
    Skipped
}

public class PipelineStep
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public StepStatus Status { get; set; } = StepStatus.NotStarted;
    public string? StatusMessage { get; set; }
    public int Order { get; set; }
}
