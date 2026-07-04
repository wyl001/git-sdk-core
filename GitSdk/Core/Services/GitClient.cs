using GitSdk.Core.GitSdk.Core.Abstractions;
using GitSdk.Core.GitSdk.Core.Commands;
using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Services;

public sealed class GitClient : IGitClient
{
    private readonly IGitCommandExecutor _executor;

    public GitClient() : this(new GitCommandExecutor()) { }

    public GitClient(IGitCommandExecutor executor)
    {
        _executor = executor;
    }

    public Task<GitCommandResult> StatusAsync(
        string workingDirectory,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        var command = new GitStatusCommand();
        var request = command.CreateRequest(workingDirectory);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> BranchAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        var command = new GitBranchCommand();
        var request = command.CreateRequest(workingDirectory, arguments);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> LogAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        var command = new GitLogCommand();
        var request = command.CreateRequest(workingDirectory, arguments);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> InitAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        var command = new GitInitCommand();
        var request = command.CreateRequest(workingDirectory, arguments);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> AddAsync(
        string workingDirectory,
        IReadOnlyList<string> pathspecs,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        if (pathspecs is null || pathspecs.Count == 0)
            throw new ArgumentException(
                "At least one pathspec is required.", nameof(pathspecs));

        var command = new GitAddCommand();
        var request = command.CreateRequest(workingDirectory, pathspecs);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> CommitAsync(
        string workingDirectory,
        string message,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException(
                "Commit message is required.", nameof(message));

        var command = new GitCommitCommand();
        var request = command.CreateRequest(workingDirectory, message, arguments);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> CheckoutAsync(
        string workingDirectory,
        string target,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        if (string.IsNullOrWhiteSpace(target))
            throw new ArgumentException(
                "Checkout target is required.", nameof(target));

        var command = new GitCheckoutCommand();
        var request = command.CreateRequest(workingDirectory, target, arguments);
        return _executor.ExecuteAsync(request, cancellationToken);
    }

    public Task<GitCommandResult> PushAsync(
        string workingDirectory,
        string? remote = null,
        string? branch = null,
        IReadOnlyList<string>? extraArguments = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workingDirectory))
            throw new ArgumentException(
                "Working directory is required.", nameof(workingDirectory));

        if (remote is null && branch is not null)
            throw new ArgumentException(
                "Remote is required when branch is specified.", nameof(branch));

        var command = new GitPushCommand();
        var request = command.CreateRequest(workingDirectory, remote, branch, extraArguments, timeout);
        return _executor.ExecuteAsync(request, cancellationToken);
    }
}
