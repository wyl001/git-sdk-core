using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitCommitCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        string message,
        IReadOnlyList<string>? arguments = null)
    {
        var args = new List<string> { "-m", message };
        if (arguments is { Count: > 0 })
            args.AddRange(arguments);

        return new GitCommandRequest(
            "commit",
            args,
            workingDirectory);
    }
}
