namespace GitSdk.Core.Models;

public class GitCommandResult
{
    public GitCommandResult(
        int exitCode,
        string standardOutput,
        string standardError,
        string? workingDirectory,
        string commandText,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt)
    {
        ExitCode = exitCode;
        StandardOutput = standardOutput;
        StandardError = standardError;
        WorkingDirectory = workingDirectory;
        CommandText = commandText;
        StartedAt = startedAt;
        FinishedAt = finishedAt;
    }

    public int ExitCode { get; }

    public string StandardOutput { get; }

    public string StandardError { get; }

    public string? WorkingDirectory { get; }

    public string CommandText { get; }

    public DateTimeOffset StartedAt { get; }

    public DateTimeOffset FinishedAt { get; }

    public TimeSpan Duration => FinishedAt - StartedAt;

    public bool Succeeded => ExitCode == 0;
}
