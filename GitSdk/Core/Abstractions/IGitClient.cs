using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Abstractions;

public interface IGitClient
{
    Task<GitCommandResult> StatusAsync(
        string workingDirectory,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> BranchAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> LogAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> InitAsync(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> AddAsync(
        string workingDirectory,
        IReadOnlyList<string> pathspecs,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> CommitAsync(
        string workingDirectory,
        string message,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> CheckoutAsync(
        string workingDirectory,
        string target,
        IReadOnlyList<string>? arguments = null,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult> PushAsync(
        string workingDirectory,
        string? remote = null,
        string? branch = null,
        IReadOnlyList<string>? extraArguments = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);
}
