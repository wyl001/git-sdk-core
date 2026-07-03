using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitBranchCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null)
    {
        return new GitCommandRequest(
            "branch",
            arguments ?? Array.Empty<string>(),
            workingDirectory);
    }
}
