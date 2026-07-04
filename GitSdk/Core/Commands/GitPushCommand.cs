using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitPushCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        string? remote = null,
        string? branch = null,
        IReadOnlyList<string>? extraArguments = null,
        TimeSpan? timeout = null)
    {
        // Parameters are assembled in reverse order vs Commit/Checkout:
        // git push requires flags (extraArguments) before positional args (remote, branch).
        var args = new List<string>();
        if (extraArguments is { Count: > 0 })
            args.AddRange(extraArguments);
        if (remote is not null)
            args.Add(remote);
        if (branch is not null)
            args.Add(branch);

        var effectiveTimeout = timeout ?? TimeSpan.FromSeconds(300);

        return new GitCommandRequest(
            "push",
            args,
            workingDirectory,
            effectiveTimeout);
    }
}
