using GitSdk.Core.GitSdk.Core.Abstractions;
using GitSdk.Core.GitSdk.Core.Infrastructure;
using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Services;

public sealed class GitCommandExecutor : IGitCommandExecutor
{
    private readonly GitExecutableLocator _locator;
    private readonly GitProcessRunner _runner;

    public GitCommandExecutor() : this(new GitExecutableLocator(), new GitProcessRunner()) { }

    public GitCommandExecutor(GitExecutableLocator locator, GitProcessRunner runner)
    {
        _locator = locator;
        _runner = runner;
    }

    public async Task<GitCommandResult> ExecuteAsync(
        GitCommandRequest request,
        CancellationToken cancellationToken = default)
    {
        var gitPath = _locator.Locate();
        var processResult = await _runner.RunAsync(gitPath, request, cancellationToken);

        return new GitCommandResult(
            processResult.ExitCode,
            processResult.StandardOutput,
            processResult.StandardError,
            request.WorkingDirectory,
            request.ToCommandText(),
            processResult.StartedAt,
            processResult.FinishedAt);
    }

    public async Task<GitCommandResult<TData>> ExecuteAsync<TData>(
        GitCommandRequest request,
        IGitResultParser<TData> parser,
        CancellationToken cancellationToken = default)
    {
        var rawResult = await ExecuteAsync(request, cancellationToken);

        try
        {
            var data = parser.Parse(rawResult);

            return new GitCommandResult<TData>(
                rawResult.ExitCode,
                rawResult.StandardOutput,
                rawResult.StandardError,
                rawResult.WorkingDirectory,
                rawResult.CommandText,
                rawResult.StartedAt,
                rawResult.FinishedAt,
                data,
                true,
                null);
        }
        catch (Exception ex)
        {
            return new GitCommandResult<TData>(
                rawResult.ExitCode,
                rawResult.StandardOutput,
                rawResult.StandardError,
                rawResult.WorkingDirectory,
                rawResult.CommandText,
                rawResult.StartedAt,
                rawResult.FinishedAt,
                default,
                false,
                ex.Message);
        }
    }
}
