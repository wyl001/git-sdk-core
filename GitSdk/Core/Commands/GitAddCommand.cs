using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitAddCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        IReadOnlyList<string> pathspecs)
    {
        return new GitCommandRequest(
            "add",
            pathspecs,
            workingDirectory);
    }
}
