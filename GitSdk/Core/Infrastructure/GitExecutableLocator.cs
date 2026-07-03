using System.Diagnostics;
using GitSdk.Core.GitSdk.Core.Exceptions;

namespace GitSdk.Core.GitSdk.Core.Infrastructure;

public sealed class GitExecutableLocator
{
    private readonly Func<string?> _pathResolver;
    private readonly Func<string, bool> _availabilityProbe;

    public GitExecutableLocator() : this(ResolveFromEnvironment, ProbeAvailability) { }

    public GitExecutableLocator(
        Func<string?> pathResolver,
        Func<string, bool> availabilityProbe)
    {
        _pathResolver = pathResolver;
        _availabilityProbe = availabilityProbe;
    }

    public string Locate()
    {
        var path = _pathResolver();

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new GitExecutableNotFoundException();
        }

        if (!_availabilityProbe(path))
        {
            throw new GitExecutableNotFoundException();
        }

        return path;
    }

    private static string? ResolveFromEnvironment()
    {
        return "git";
    }

    private static bool ProbeAvailability(string gitPath)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = gitPath,
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            if (!process.Start())
            {
                return false;
            }

            process.WaitForExit(3000);
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}
