using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitLogCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null)
    {
        return new GitCommandRequest(
            "log",
            arguments ?? Array.Empty<string>(),
            workingDirectory);
    }
}
