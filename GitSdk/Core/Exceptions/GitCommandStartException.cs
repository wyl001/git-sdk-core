namespace GitSdk.Core.GitSdk.Core.Exceptions;

public sealed class GitCommandStartException : Exception
{
    public GitCommandStartException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
