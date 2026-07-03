using GitSdk.Core.GitSdk.Core.Abstractions;
using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitVersionCommand : IGitResultParser<GitVersionInfo>
{
    public GitCommandRequest CreateRequest()
    {
        return new GitCommandRequest("--version", Array.Empty<string>());
    }

    public GitVersionInfo Parse(GitCommandResult result)
    {
        const string prefix = "git version ";

        if (!result.StandardOutput.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Unexpected version format.");
        }

        return new GitVersionInfo(result.StandardOutput[prefix.Length..].Trim());
    }
}
