namespace GitSdk.Core.GitSdk.Core.Exceptions;

public sealed class GitExecutableNotFoundException : Exception
{
    public GitExecutableNotFoundException()
        : base("Git executable was not found on the current system.")
    {
    }
}
