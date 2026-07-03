namespace GitSdk.Core.GitSdk.Core.Abstractions;

public interface IGitResultParser<TData>
{
    TData Parse(Models.GitCommandResult result);
}
