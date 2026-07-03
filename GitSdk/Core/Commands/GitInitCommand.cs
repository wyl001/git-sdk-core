using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitInitCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        IReadOnlyList<string>? arguments = null)
    {
        return new GitCommandRequest(
            "init",
            arguments ?? Array.Empty<string>(),
            workingDirectory);
    }
}
