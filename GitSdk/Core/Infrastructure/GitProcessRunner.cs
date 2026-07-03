using System.Diagnostics;
using GitSdk.Core.GitSdk.Core.Exceptions;
using GitSdk.Core.Models;

namespace GitSdk.Core.GitSdk.Core.Infrastructure;

public class GitProcessRunner
{
    private static string BuildArguments(GitCommandRequest request)
    {
        if (request.Arguments.Count == 0)
            return request.Subcommand;

        var quoted = request.Arguments.Select(QuoteArgument);
        return $"{request.Subcommand} {string.Join(" ", quoted)}";
    }

    private static string QuoteArgument(string arg)
    {
        if (string.IsNullOrEmpty(arg))
            return "\"\"";

        if (!arg.Contains(' ') && !arg.Contains('"'))
            return arg;

        return $"\"{arg.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"";
    }

    public virtual async Task<GitProcessRunResult> RunAsync(
        string gitPath,
        GitCommandRequest request,
        CancellationToken cancellationToken)
    {
        var startedAt = DateTimeOffset.UtcNow;
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = gitPath,
                Arguments = BuildArguments(request),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = request.WorkingDirectory ?? Environment.CurrentDirectory
            }
        };

        try
        {
            if (!process.Start())
            {
                throw new GitCommandStartException("Failed to start git process.");
            }
        }
        catch (Exception ex) when (ex is not GitCommandStartException)
        {
            throw new GitCommandStartException("Failed to start git process.", ex);
        }

        using var timeoutCts = request.Timeout.HasValue
            ? new CancellationTokenSource(request.Timeout.Value)
            : null;
        using var linkedCts = timeoutCts is null
            ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            : CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        var standardOutputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardErrorTask = process.StandardError.ReadToEndAsync(cancellationToken);

        try
        {
            await process.WaitForExitAsync(linkedCts.Token);
        }
        catch (OperationCanceledException) when (timeoutCts?.IsCancellationRequested == true)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
            }

            throw new GitCommandTimeoutException(request.Timeout!.Value);
        }

        var standardOutput = await standardOutputTask;
        var standardError = await standardErrorTask;
        var finishedAt = DateTimeOffset.UtcNow;

        return new GitProcessRunResult(
            process.ExitCode,
            standardOutput,
            standardError,
            startedAt,
            finishedAt);
    }
}

public sealed record GitProcessRunResult(
    int ExitCode,
    string StandardOutput,
    string StandardError,
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt);
