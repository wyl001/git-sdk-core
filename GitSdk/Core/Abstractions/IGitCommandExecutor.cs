using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Abstractions;

public interface IGitCommandExecutor
{
    Task<GitCommandResult> ExecuteAsync(
        GitCommandRequest request,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult<TData>> ExecuteAsync<TData>(
        GitCommandRequest request,
        IGitResultParser<TData> parser,
        CancellationToken cancellationToken = default);
}
