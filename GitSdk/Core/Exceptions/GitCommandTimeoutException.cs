namespace GitSdk.Core.GitSdk.Core.Exceptions;

public sealed class GitCommandTimeoutException : Exception
{
    public GitCommandTimeoutException(TimeSpan timeout)
        : base($"Git command execution timed out after {timeout}.")
    {
        Timeout = timeout;
    }

    public TimeSpan Timeout { get; }
}
