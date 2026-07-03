using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Commands;

public sealed class GitCheckoutCommand
{
    public GitCommandRequest CreateRequest(
        string workingDirectory,
        string target,
        IReadOnlyList<string>? arguments = null)
    {
        var args = new List<string> { target };
        if (arguments is { Count: > 0 })
            args.AddRange(arguments);

        return new GitCommandRequest(
            "checkout",
            args,
            workingDirectory);
    }
}
