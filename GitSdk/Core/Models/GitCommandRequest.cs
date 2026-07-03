namespace GitSdk.Core.Models;

public sealed class GitCommandRequest
{
    public GitCommandRequest(
        string subcommand,
        IReadOnlyList<string> arguments,
        string? workingDirectory = null,
        TimeSpan? timeout = null)
    {
        if (string.IsNullOrWhiteSpace(subcommand))
        {
            throw new ArgumentException("Subcommand is required.", nameof(subcommand));
        }

        Subcommand = subcommand;
        Arguments = arguments ?? Array.Empty<string>();
        WorkingDirectory = workingDirectory;
        Timeout = timeout;
    }

    public string Subcommand { get; }

    public IReadOnlyList<string> Arguments { get; }

    public string? WorkingDirectory { get; }

    public TimeSpan? Timeout { get; }

    public string ToCommandText()
    {
        return Arguments.Count == 0
            ? $"git {Subcommand}"
            : $"git {Subcommand} {string.Join(" ", Arguments)}";
    }
}
