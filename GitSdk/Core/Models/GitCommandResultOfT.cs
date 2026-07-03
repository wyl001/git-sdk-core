namespace GitSdk.Core.Models;

public sealed class GitCommandResult<TData> : GitCommandResult
{
    public GitCommandResult(
        int exitCode,
        string standardOutput,
        string standardError,
        string? workingDirectory,
        string commandText,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt,
        TData? data,
        bool parseSucceeded,
        string? parseError)
        : base(
            exitCode,
            standardOutput,
            standardError,
            workingDirectory,
            commandText,
            startedAt,
            finishedAt)
    {
        Data = data;
        ParseSucceeded = parseSucceeded;
        ParseError = parseError;
    }

    public TData? Data { get; }

    public bool ParseSucceeded { get; }

    public string? ParseError { get; }
}
