using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitStatusCommand
{
    public GitCommandRequest CreateRequest(string workingDirectory)
    {
        return new GitCommandRequest(
            "status",
            Array.Empty<string>(),
            workingDirectory);
    }
}
