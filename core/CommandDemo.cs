using System;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace git_sdk_core.core;

public class CommandDemo
{
    
    public void Command(string repo, string args)
    {
        ProcessStartInfo psi = new ProcessStartInfo()
        {
            FileName = "git",
            Arguments = $"-C {repo} {args}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process? process = Process.Start(psi);
        if (process is null)
        {
            return;
        }

        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            var error = process.StandardError.ReadToEnd();
            Console.WriteLine($"运行命令错误：{error}");
            return;
        }
        Console.WriteLine($"ok : {output}");
    }
}