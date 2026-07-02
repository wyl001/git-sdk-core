# Git 执行内核 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `GitSdk.Core` 中实现一个可复用的异步 Git 通用执行内核，返回统一结果对象，并为结构化解析提供稳定入口。

**Architecture:** 该实现以通用执行器为核心，通过 `GitCommandRequest` 描述命令，通过 `GitCommandResult` / `GitCommandResult<TData>` 表达原始结果与结构化结果。高层强类型命令对象暂只落一个最小示例用于验证“薄包装 + 可选解析器”模式，不扩展到完整命令集。

**Tech Stack:** .NET 10、C#、`dotnet test`、原生 `System.Diagnostics.Process`

## Global Constraints

- 只实现底层执行内核所必需的能力
- 底层提供通用执行器，高层提供强类型命令对象
- 无论成功失败，保留原始标准输出和标准错误
- 执行失败、命令失败、解析失败三者分离
- 不为了未来扩展引入过多抽象，但要保留结构化解析入口
- 不包含 Git 二进制的内置分发、下载或安装
- 不包含凭证交互能力
- 不包含实时流式输出订阅
- 不包含自动重试机制
- 不包含大而全的高层 Git 命令覆盖
- 强依赖系统已安装 Git
- 只提供异步 API
- 非零退出码不作为异常抛出，而是通过结果对象返回
- 通过参数列表而不是整段 shell 字符串描述命令

---

## File Structure

本计划按以下文件边界落地：

- `git-sdk-core.csproj`
  - 增加测试项目引用所需的解决方案结构调整，不改包的发布定位。
- `git-sdk-core.slnx`
  - 将主库项目和测试项目都纳入解决方案。
- `Class1.cs`
  - 删除占位类，避免与真实入口并存。
- `GitSdk/Core/Abstractions/IGitCommandExecutor.cs`
  - 定义通用执行器接口。
- `GitSdk/Core/Abstractions/IGitResultParser.cs`
  - 定义原始结果到结构化结果的解析协议。
- `GitSdk/Core/Models/GitCommandRequest.cs`
  - 定义命令请求对象。
- `GitSdk/Core/Models/GitCommandResult.cs`
  - 定义原始结果对象。
- `GitSdk/Core/Models/GitCommandResultOfT.cs`
  - 定义泛型结果对象。
- `GitSdk/Core/Exceptions/GitExecutableNotFoundException.cs`
  - 表达系统中找不到 `git` 的异常。
- `GitSdk/Core/Exceptions/GitCommandStartException.cs`
  - 表达进程启动失败。
- `GitSdk/Core/Exceptions/GitCommandTimeoutException.cs`
  - 表达执行超时。
- `GitSdk/Core/Infrastructure/GitProcessRunner.cs`
  - 封装 `ProcessStartInfo` 创建与异步进程运行。
- `GitSdk/Core/Infrastructure/GitExecutableLocator.cs`
  - 负责按需探测系统 `git` 并验证其可调用。
- `GitSdk/Core/Services/GitCommandExecutor.cs`
  - 执行器主实现，协调探测、执行、结果构建和解析。
- `GitSdk/Core/Commands/GitVersionCommand.cs`
  - 最小强类型命令对象示例。
- `GitSdk/Core/Commands/GitVersionInfo.cs`
  - `git --version` 的结构化结果模型。
- `GitSdk.Core.Tests/GitSdk.Core.Tests.csproj`
  - 测试项目。
- `GitSdk.Core.Tests/Models/GitCommandRequestTests.cs`
  - 请求对象与命令文本构建测试。
- `GitSdk.Core.Tests/Models/GitCommandResultTests.cs`
  - 结果对象行为测试。
- `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs`
  - 执行器单元测试，使用可控 runner/stub。
- `GitSdk.Core.Tests/Commands/GitVersionCommandTests.cs`
  - 强类型命令和解析器示例测试。
- `GitSdk.Core.Tests/Integration/GitCommandExecutorIntegrationTests.cs`
  - 真实 Git 集成测试。

说明：

- 目录以职责拆分，避免单文件承担过多责任。
- 首版只增加一个最小强类型命令 `GitVersionCommand`，用于验证设计，不越界到 `status/log/clone`。
- 计划假定测试项目使用主流测试框架；实现时可根据团队偏好选择 `xUnit`，但不要为此再引入额外抽象。

### Task 1: 建立项目骨架与基础测试项目

**Files:**
- Modify: `git-sdk-core.slnx`
- Modify: `git-sdk-core.csproj`
- Delete: `Class1.cs`
- Create: `GitSdk.Core.Tests/GitSdk.Core.Tests.csproj`

**Interfaces:**
- Consumes: 无
- Produces:
  - 解决方案包含 `git-sdk-core.csproj` 和 `GitSdk.Core.Tests/GitSdk.Core.Tests.csproj`
  - 主库命名空间基线使用 `GitSdk.Core`
  - 可运行 `dotnet test`

- [ ] **Step 1: 写一个会失败的测试项目引用检查**

在 `GitSdk.Core.Tests/GitSdk.Core.Tests.csproj` 中先建立最小测试项目，内容如下：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\git-sdk-core.csproj" />
  </ItemGroup>
</Project>
```

- [ ] **Step 2: 将测试项目加入解决方案并删除占位类**

把 `git-sdk-core.slnx` 改成：

```xml
<Solution>
  <Project Path="git-sdk-core.csproj" />
  <Project Path="GitSdk.Core.Tests/GitSdk.Core.Tests.csproj" />
</Solution>
```

删除 `Class1.cs`，避免空类型污染公共 API。

- [ ] **Step 3: 统一主库命名空间基线**

把 `git-sdk-core.csproj` 中的根命名空间改为：

```xml
<RootNamespace>GitSdk.Core</RootNamespace>
```

保留现有打包配置，不新增计划外元数据。

- [ ] **Step 4: 运行测试命令验证当前失败来自“尚无测试文件”而不是项目结构错误**

Run: `dotnet test`

Expected: 测试项目可以被还原和发现；如果因没有测试文件而显示 0 tests 或通过，都算结构正确；不应出现项目引用损坏或解决方案解析失败。

- [ ] **Step 5: Commit**

```bash
git add git-sdk-core.slnx git-sdk-core.csproj GitSdk.Core.Tests/GitSdk.Core.Tests.csproj Class1.cs
git commit -m "chore: scaffold git execution kernel projects"
```

### Task 2: 定义请求对象与解析接口

**Files:**
- Create: `GitSdk/Core/Abstractions/IGitResultParser.cs`
- Create: `GitSdk/Core/Models/GitCommandRequest.cs`
- Test: `GitSdk.Core.Tests/Models/GitCommandRequestTests.cs`

**Interfaces:**
- Consumes:
  - `namespace GitSdk.Core`
- Produces:
  - `public interface IGitResultParser<TData> { TData Parse(GitCommandResult result); }`
  - `public sealed class GitCommandRequest`
  - `public GitCommandRequest(string subcommand, IReadOnlyList<string> arguments, string? workingDirectory = null, TimeSpan? timeout = null)`
  - `public string ToCommandText()`

- [ ] **Step 1: 写请求对象的失败测试**

创建 `GitSdk.Core.Tests/Models/GitCommandRequestTests.cs`：

```csharp
using FluentAssertions;
using GitSdk.Core.Models;
using Xunit;

namespace GitSdk.Core.Tests.Models;

public sealed class GitCommandRequestTests
{
    [Fact]
    public void ToCommandText_JoinsSubcommandAndArgumentsInOrder()
    {
        var request = new GitCommandRequest(
            "log",
            new[] { "--oneline", "-5" },
            "/repo");

        request.ToCommandText().Should().Be("git log --oneline -5");
    }
}
```

- [ ] **Step 2: 让测试项目具备断言库**

在 `GitSdk.Core.Tests/GitSdk.Core.Tests.csproj` 增加：

```xml
<PackageReference Include="FluentAssertions" Version="6.12.1" />
```

- [ ] **Step 3: 运行单测确认因类型缺失而失败**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandRequestTests"`

Expected: FAIL，提示 `GitCommandRequest` 或相关命名空间不存在。

- [ ] **Step 4: 写最小实现**

创建 `GitSdk/Core/Abstractions/IGitResultParser.cs`：

```csharp
namespace GitSdk.Core.Abstractions;

public interface IGitResultParser<TData>
{
    TData Parse(Models.GitCommandResult result);
}
```

创建 `GitSdk/Core/Models/GitCommandRequest.cs`：

```csharp
namespace GitSdk.Core.Models;

public sealed class GitCommandRequest
{
    public GitCommandRequest(
        string subcommand,
        IReadOnlyList<string> arguments,
        string? workingDirectory = null,
        TimeSpan? timeout = null)
    {
        if (string.IsNullOrWhiteSpace(subcommand))
        {
            throw new ArgumentException("Subcommand is required.", nameof(subcommand));
        }

        Subcommand = subcommand;
        Arguments = arguments ?? Array.Empty<string>();
        WorkingDirectory = workingDirectory;
        Timeout = timeout;
    }

    public string Subcommand { get; }

    public IReadOnlyList<string> Arguments { get; }

    public string? WorkingDirectory { get; }

    public TimeSpan? Timeout { get; }

    public string ToCommandText()
    {
        return Arguments.Count == 0
            ? $"git {Subcommand}"
            : $"git {Subcommand} {string.Join(" ", Arguments)}";
    }
}
```

- [ ] **Step 5: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandRequestTests"`

Expected: PASS

- [ ] **Step 6: Commit**

```bash
git add GitSdk.Core.Tests/GitSdk.Core.Tests.csproj GitSdk.Core.Tests/Models/GitCommandRequestTests.cs GitSdk/Core/Abstractions/IGitResultParser.cs GitSdk/Core/Models/GitCommandRequest.cs
git commit -m "feat: add git command request model"
```

### Task 3: 定义原始结果对象与泛型结果对象

**Files:**
- Create: `GitSdk/Core/Models/GitCommandResult.cs`
- Create: `GitSdk/Core/Models/GitCommandResultOfT.cs`
- Test: `GitSdk.Core.Tests/Models/GitCommandResultTests.cs`

**Interfaces:**
- Consumes:
  - `GitSdk.Core.Models.GitCommandRequest`
- Produces:
  - `public class GitCommandResult`
  - `public sealed class GitCommandResult<TData> : GitCommandResult`
  - `public bool Succeeded { get; }`
  - `public bool ParseSucceeded { get; }`

- [ ] **Step 1: 写结果对象行为测试**

创建 `GitSdk.Core.Tests/Models/GitCommandResultTests.cs`：

```csharp
using FluentAssertions;
using GitSdk.Core.Models;
using Xunit;

namespace GitSdk.Core.Tests.Models;

public sealed class GitCommandResultTests
{
    [Fact]
    public void Succeeded_IsTrue_WhenExitCodeIsZero()
    {
        var result = new GitCommandResult(
            exitCode: 0,
            standardOutput: "ok",
            standardError: "",
            workingDirectory: "/repo",
            commandText: "git status",
            startedAt: DateTimeOffset.Parse("2026-07-02T00:00:00+00:00"),
            finishedAt: DateTimeOffset.Parse("2026-07-02T00:00:01+00:00"));

        result.Succeeded.Should().BeTrue();
        result.Duration.Should().Be(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void GenericResult_PreservesParseFailureWithoutThrowing()
    {
        var result = new GitCommandResult<string>(
            exitCode: 0,
            standardOutput: "git version invalid",
            standardError: "",
            workingDirectory: null,
            commandText: "git --version",
            startedAt: DateTimeOffset.Parse("2026-07-02T00:00:00+00:00"),
            finishedAt: DateTimeOffset.Parse("2026-07-02T00:00:01+00:00"),
            data: null,
            parseSucceeded: false,
            parseError: "Unexpected version format.");

        result.ParseSucceeded.Should().BeFalse();
        result.ParseError.Should().Be("Unexpected version format.");
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandResultTests"`

Expected: FAIL，提示 `GitCommandResult` 类型不存在。

- [ ] **Step 3: 写最小实现**

创建 `GitSdk/Core/Models/GitCommandResult.cs`：

```csharp
namespace GitSdk.Core.Models;

public class GitCommandResult
{
    public GitCommandResult(
        int exitCode,
        string standardOutput,
        string standardError,
        string? workingDirectory,
        string commandText,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt)
    {
        ExitCode = exitCode;
        StandardOutput = standardOutput;
        StandardError = standardError;
        WorkingDirectory = workingDirectory;
        CommandText = commandText;
        StartedAt = startedAt;
        FinishedAt = finishedAt;
    }

    public int ExitCode { get; }

    public string StandardOutput { get; }

    public string StandardError { get; }

    public string? WorkingDirectory { get; }

    public string CommandText { get; }

    public DateTimeOffset StartedAt { get; }

    public DateTimeOffset FinishedAt { get; }

    public TimeSpan Duration => FinishedAt - StartedAt;

    public bool Succeeded => ExitCode == 0;
}
```

创建 `GitSdk/Core/Models/GitCommandResultOfT.cs`：

```csharp
namespace GitSdk.Core.Models;

public sealed class GitCommandResult<TData> : GitCommandResult
{
    public GitCommandResult(
        int exitCode,
        string standardOutput,
        string standardError,
        string? workingDirectory,
        string commandText,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt,
        TData? data,
        bool parseSucceeded,
        string? parseError)
        : base(
            exitCode,
            standardOutput,
            standardError,
            workingDirectory,
            commandText,
            startedAt,
            finishedAt)
    {
        Data = data;
        ParseSucceeded = parseSucceeded;
        ParseError = parseError;
    }

    public TData? Data { get; }

    public bool ParseSucceeded { get; }

    public string? ParseError { get; }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandResultTests"`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add GitSdk/Core/Models/GitCommandResult.cs GitSdk/Core/Models/GitCommandResultOfT.cs GitSdk.Core.Tests/Models/GitCommandResultTests.cs
git commit -m "feat: add git command result models"
```

### Task 4: 定义执行器接口与异常模型

**Files:**
- Create: `GitSdk/Core/Abstractions/IGitCommandExecutor.cs`
- Create: `GitSdk/Core/Exceptions/GitExecutableNotFoundException.cs`
- Create: `GitSdk/Core/Exceptions/GitCommandStartException.cs`
- Create: `GitSdk/Core/Exceptions/GitCommandTimeoutException.cs`
- Test: `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs`

**Interfaces:**
- Consumes:
  - `GitSdk.Core.Models.GitCommandRequest`
  - `GitSdk.Core.Models.GitCommandResult`
- Produces:
  - `Task<GitCommandResult> ExecuteAsync(GitCommandRequest request, CancellationToken cancellationToken = default)`
  - `Task<GitCommandResult<TData>> ExecuteAsync<TData>(GitCommandRequest request, IGitResultParser<TData> parser, CancellationToken cancellationToken = default)`

- [ ] **Step 1: 写接口驱动的失败测试**

创建 `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs`：

```csharp
using FluentAssertions;
using GitSdk.Core.Abstractions;
using Xunit;

namespace GitSdk.Core.Tests.Services;

public sealed class GitCommandExecutorTests
{
    [Fact]
    public void Interface_HasAsyncMethodsOnly()
    {
        var methods = typeof(IGitCommandExecutor).GetMethods();

        methods.Should().OnlyContain(method => method.Name == "ExecuteAsync");
        methods.Should().OnlyContain(method => method.ReturnType.Name.StartsWith("Task"));
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.Interface_HasAsyncMethodsOnly"`

Expected: FAIL，提示 `IGitCommandExecutor` 不存在。

- [ ] **Step 3: 写接口与异常最小实现**

创建 `GitSdk/Core/Abstractions/IGitCommandExecutor.cs`：

```csharp
using GitSdk.Core.Models;

namespace GitSdk.Core.Abstractions;

public interface IGitCommandExecutor
{
    Task<GitCommandResult> ExecuteAsync(
        GitCommandRequest request,
        CancellationToken cancellationToken = default);

    Task<GitCommandResult<TData>> ExecuteAsync<TData>(
        GitCommandRequest request,
        IGitResultParser<TData> parser,
        CancellationToken cancellationToken = default);
}
```

创建三个异常类型：

```csharp
namespace GitSdk.Core.Exceptions;

public sealed class GitExecutableNotFoundException : Exception
{
    public GitExecutableNotFoundException()
        : base("Git executable was not found on the current system.")
    {
    }
}
```

```csharp
namespace GitSdk.Core.Exceptions;

public sealed class GitCommandStartException : Exception
{
    public GitCommandStartException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
```

```csharp
namespace GitSdk.Core.Exceptions;

public sealed class GitCommandTimeoutException : Exception
{
    public GitCommandTimeoutException(TimeSpan timeout)
        : base($"Git command execution timed out after {timeout}.")
    {
        Timeout = timeout;
    }

    public TimeSpan Timeout { get; }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.Interface_HasAsyncMethodsOnly"`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add GitSdk/Core/Abstractions/IGitCommandExecutor.cs GitSdk/Core/Exceptions/GitExecutableNotFoundException.cs GitSdk/Core/Exceptions/GitCommandStartException.cs GitSdk/Core/Exceptions/GitCommandTimeoutException.cs GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs
git commit -m "feat: add git command executor contracts"
```

### Task 5: 实现 Git 可执行文件探测与进程运行器

**Files:**
- Create: `GitSdk/Core/Infrastructure/GitExecutableLocator.cs`
- Create: `GitSdk/Core/Infrastructure/GitProcessRunner.cs`
- Modify: `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs`

**Interfaces:**
- Consumes:
  - `GitSdk.Core.Exceptions.GitExecutableNotFoundException`
  - `GitSdk.Core.Exceptions.GitCommandStartException`
- Produces:
  - `public sealed class GitExecutableLocator`
  - `public string Locate()`
  - `public class GitProcessRunner`
  - `public virtual Task<GitProcessRunResult> RunAsync(string gitPath, GitCommandRequest request, CancellationToken cancellationToken)`

- [ ] **Step 1: 写探测失败测试**

往 `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs` 追加：

```csharp
using GitSdk.Core.Exceptions;
using GitSdk.Core.Infrastructure;
using FluentAssertions;
using Xunit;

[Fact]
public void Locate_Throws_WhenGitPathResolverReturnsNull()
{
    var locator = new GitExecutableLocator(
        () => null,
        _ => true);

    var action = () => locator.Locate();

    action.Should().Throw<GitExecutableNotFoundException>();
}

[Fact]
public void Locate_Throws_WhenGitExecutableCannotBeInvoked()
{
    var locator = new GitExecutableLocator(
        () => "git",
        _ => false);

    var action = () => locator.Locate();

    action.Should().Throw<GitExecutableNotFoundException>();
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.Locate_Throws_WhenGitPathResolverReturnsNull"`

Expected: FAIL，提示 `GitExecutableLocator` 不存在或构造签名不匹配。

- [ ] **Step 3: 写最小实现**

创建 `GitSdk/Core/Infrastructure/GitExecutableLocator.cs`：

```csharp
using GitSdk.Core.Exceptions;

namespace GitSdk.Core.Infrastructure;

public sealed class GitExecutableLocator
{
    private readonly Func<string?> _pathResolver;
    private readonly Func<string, bool> _availabilityProbe;

    public GitExecutableLocator(
        Func<string?>? pathResolver = null,
        Func<string, bool>? availabilityProbe = null)
    {
        _pathResolver = pathResolver ?? ResolveFromEnvironment;
        _availabilityProbe = availabilityProbe ?? ProbeAvailability;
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
```

创建 `GitSdk/Core/Infrastructure/GitProcessRunner.cs`：

```csharp
using System.Diagnostics;
using GitSdk.Core.Exceptions;
using GitSdk.Core.Models;

namespace GitSdk.Core.Infrastructure;

public class GitProcessRunner
{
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
                Arguments = string.Join(" ", new[] { request.Subcommand, .. request.Arguments }),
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
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.Locate_"`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add GitSdk/Core/Infrastructure/GitExecutableLocator.cs GitSdk/Core/Infrastructure/GitProcessRunner.cs GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs
git commit -m "feat: add git executable locator and process runner"
```

### Task 6: 实现通用执行器

**Files:**
- Create: `GitSdk/Core/Services/GitCommandExecutor.cs`
- Modify: `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs`

**Interfaces:**
- Consumes:
  - `IGitCommandExecutor`
  - `GitExecutableLocator`
  - `GitProcessRunner`
  - `GitCommandRequest`
  - `GitCommandResult`
  - `IGitResultParser<TData>`
- Produces:
  - `public sealed class GitCommandExecutor : IGitCommandExecutor`
  - 非泛型与泛型 `ExecuteAsync` 实现

- [ ] **Step 1: 写“非零退出码仍返回结果对象”的失败测试**

在 `GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs` 中增加可控 stub，并追加测试：

```csharp
[Fact]
public async Task ExecuteAsync_ReturnsResult_WhenExitCodeIsNonZero()
{
    var executor = new GitCommandExecutor(
        new GitExecutableLocator(() => "git"),
        new StubGitProcessRunner(new GitProcessRunResult(
            128,
            "",
            "fatal: not a git repository",
            DateTimeOffset.Parse("2026-07-02T00:00:00+00:00"),
            DateTimeOffset.Parse("2026-07-02T00:00:01+00:00"))));

    var result = await executor.ExecuteAsync(
        new GitCommandRequest("status", Array.Empty<string>(), "/repo"));

    result.Succeeded.Should().BeFalse();
    result.ExitCode.Should().Be(128);
    result.StandardError.Should().Contain("fatal");
}

private sealed class StubGitProcessRunner : GitProcessRunner
{
    private readonly GitProcessRunResult _result;

    public StubGitProcessRunner(GitProcessRunResult result)
    {
        _result = result;
    }

    public override Task<GitProcessRunResult> RunAsync(
        string gitPath,
        GitCommandRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(_result);
    }
}
```

- [ ] **Step 2: 调整 `GitProcessRunner` 以支持测试替身，并运行测试确认失败**

先把 `GitProcessRunner.RunAsync` 改为 `virtual`，然后执行：

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.ExecuteAsync_ReturnsResult_WhenExitCodeIsNonZero"`

Expected: FAIL，提示 `GitCommandExecutor` 不存在。

- [ ] **Step 3: 写最小执行器实现**

创建 `GitSdk/Core/Services/GitCommandExecutor.cs`：

```csharp
using GitSdk.Core.Abstractions;
using GitSdk.Core.Infrastructure;
using GitSdk.Core.Models;

namespace GitSdk.Core.Services;

public sealed class GitCommandExecutor : IGitCommandExecutor
{
    private readonly GitExecutableLocator _locator;
    private readonly GitProcessRunner _runner;

    public GitCommandExecutor(
        GitExecutableLocator? locator = null,
        GitProcessRunner? runner = null)
    {
        _locator = locator ?? new GitExecutableLocator();
        _runner = runner ?? new GitProcessRunner();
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
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.ExecuteAsync_ReturnsResult_WhenExitCodeIsNonZero"`

Expected: PASS

- [ ] **Step 5: 增加解析失败不抛异常的测试**

追加测试：

```csharp
[Fact]
public async Task ExecuteAsync_ReturnsParseFailure_WhenParserThrows()
{
    var executor = new GitCommandExecutor(
        new GitExecutableLocator(() => "git"),
        new StubGitProcessRunner(new GitProcessRunResult(
            0,
            "git version invalid",
            "",
            DateTimeOffset.Parse("2026-07-02T00:00:00+00:00"),
            DateTimeOffset.Parse("2026-07-02T00:00:01+00:00"))));

    var result = await executor.ExecuteAsync(
        new GitCommandRequest("--version", Array.Empty<string>()),
        new ThrowingParser());

    result.ParseSucceeded.Should().BeFalse();
    result.ParseError.Should().NotBeNullOrWhiteSpace();
}

private sealed class ThrowingParser : IGitResultParser<string>
{
    public string Parse(GitCommandResult result)
    {
        throw new InvalidOperationException("Unexpected version format.");
    }
}
```

- [ ] **Step 6: 运行新增测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorTests.ExecuteAsync_ReturnsParseFailure_WhenParserThrows"`

Expected: PASS

- [ ] **Step 7: Commit**

```bash
git add GitSdk/Core/Infrastructure/GitProcessRunner.cs GitSdk/Core/Services/GitCommandExecutor.cs GitSdk.Core.Tests/Services/GitCommandExecutorTests.cs
git commit -m "feat: implement git command executor"
```

### Task 7: 增加最小强类型命令示例

**Files:**
- Create: `GitSdk/Core/Commands/GitVersionInfo.cs`
- Create: `GitSdk/Core/Commands/GitVersionCommand.cs`
- Create: `GitSdk.Core.Tests/Commands/GitVersionCommandTests.cs`

**Interfaces:**
- Consumes:
  - `GitCommandRequest`
  - `IGitResultParser<GitVersionInfo>`
- Produces:
  - `public sealed record GitVersionInfo(string Value)`
  - `public sealed class GitVersionCommand : IGitResultParser<GitVersionInfo>`
  - `public GitCommandRequest CreateRequest()`

- [ ] **Step 1: 写强类型命令的失败测试**

创建 `GitSdk.Core.Tests/Commands/GitVersionCommandTests.cs`：

```csharp
using FluentAssertions;
using GitSdk.Core.Commands;
using Xunit;

namespace GitSdk.Core.Tests.Commands;

public sealed class GitVersionCommandTests
{
    [Fact]
    public void CreateRequest_BuildsVersionCommand()
    {
        var command = new GitVersionCommand();

        var request = command.CreateRequest();

        request.Subcommand.Should().Be("--version");
        request.Arguments.Should().BeEmpty();
    }

    [Fact]
    public void Parse_ReturnsStructuredVersion()
    {
        var command = new GitVersionCommand();
        var result = new GitSdk.Core.Models.GitCommandResult(
            0,
            "git version 2.39.5",
            "",
            null,
            "git --version",
            DateTimeOffset.Parse("2026-07-02T00:00:00+00:00"),
            DateTimeOffset.Parse("2026-07-02T00:00:01+00:00"));

        command.Parse(result).Value.Should().Be("2.39.5");
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test --filter "FullyQualifiedName~GitVersionCommandTests"`

Expected: FAIL，提示 `GitVersionCommand` 不存在。

- [ ] **Step 3: 写最小实现**

创建 `GitSdk/Core/Commands/GitVersionInfo.cs`：

```csharp
namespace GitSdk.Core.Commands;

public sealed record GitVersionInfo(string Value);
```

创建 `GitSdk/Core/Commands/GitVersionCommand.cs`：

```csharp
using GitSdk.Core.Abstractions;
using GitSdk.Core.Models;

namespace GitSdk.Core.Commands;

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
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test --filter "FullyQualifiedName~GitVersionCommandTests"`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add GitSdk/Core/Commands/GitVersionInfo.cs GitSdk/Core/Commands/GitVersionCommand.cs GitSdk.Core.Tests/Commands/GitVersionCommandTests.cs
git commit -m "feat: add typed git version command"
```

### Task 8: 补齐真实 Git 集成测试

**Files:**
- Create: `GitSdk.Core.Tests/Integration/GitCommandExecutorIntegrationTests.cs`

**Interfaces:**
- Consumes:
  - `GitCommandExecutor`
  - `GitCommandRequest`
  - `GitVersionCommand`
- Produces:
  - 对真实系统 Git 的最小集成验证

- [ ] **Step 1: 写真实 Git 集成测试**

创建 `GitSdk.Core.Tests/Integration/GitCommandExecutorIntegrationTests.cs`：

```csharp
using FluentAssertions;
using GitSdk.Core.Commands;
using GitSdk.Core.Services;
using Xunit;

namespace GitSdk.Core.Tests.Integration;

public sealed class GitCommandExecutorIntegrationTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsVersionOutput_FromRealGit()
    {
        var executor = new GitCommandExecutor();
        var command = new GitVersionCommand();

        var result = await executor.ExecuteAsync(command.CreateRequest(), command);

        result.Succeeded.Should().BeTrue();
        result.ParseSucceeded.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Value.Should().NotBeNullOrWhiteSpace();
    }
}
```

- [ ] **Step 2: 运行集成测试确认行为**

Run: `dotnet test --filter "FullyQualifiedName~GitCommandExecutorIntegrationTests.ExecuteAsync_ReturnsVersionOutput_FromRealGit" -v normal`

Expected: 在当前机器安装了 `git` 的前提下 PASS；如果环境没有安装 `git`，应 FAIL 且异常类型为 `GitExecutableNotFoundException`，不要吞掉异常。

- [ ] **Step 3: 运行全量测试**

Run: `dotnet test`

Expected: 全部测试通过；若集成测试因机器缺少 `git` 失败，记录该前置条件，不要修改设计绕开。

- [ ] **Step 4: Commit**

```bash
git add GitSdk.Core.Tests/Integration/GitCommandExecutorIntegrationTests.cs
git commit -m "test: add git executor integration coverage"
```

### Task 9: 最终清理与文档校验

**Files:**
- Modify: `git-sdk-core.csproj`（仅当需要补齐测试或打包一致性）

**Interfaces:**
- Consumes:
  - 前面任务产出的所有公共类型
- Produces:
  - 可编译、可测试、可打包的最小执行内核

- [ ] **Step 1: 检查主库公开 API 是否只包含计划内类型**

手工检查以下公开类型是否存在且命名一致：

```text
GitSdk.Core.Abstractions.IGitCommandExecutor
GitSdk.Core.Abstractions.IGitResultParser<TData>
GitSdk.Core.Models.GitCommandRequest
GitSdk.Core.Models.GitCommandResult
GitSdk.Core.Models.GitCommandResult<TData>
GitSdk.Core.Services.GitCommandExecutor
GitSdk.Core.Commands.GitVersionCommand
GitSdk.Core.Commands.GitVersionInfo
```

如果发现额外的占位公开类型，删除它们。

- [ ] **Step 2: 运行打包命令**

Run: `dotnet pack git-sdk-core.csproj -c Release`

Expected: 成功生成 NuGet 包；不应因测试项目、占位类或命名空间问题失败。

- [ ] **Step 3: 运行最终测试**

Run: `dotnet test`

Expected: PASS

- [ ] **Step 4: Commit**

```bash
git add git-sdk-core.csproj
git commit -m "chore: finalize git execution kernel package"
```

## Self-Review

### 1. Spec coverage

- “提供一个稳定的 Git 命令执行内核” 对应 Task 4、Task 5、Task 6。
- “以通用执行器作为底层核心能力” 对应 Task 4、Task 6。
- “允许构建强类型命令对象作为薄包装” 对应 Task 7。
- “只提供异步 API” 对应 Task 4 的接口测试与实现。
- “非零退出码不作为异常抛出” 对应 Task 6 的失败测试。
- “为未来的结构化结果解析预留协议和返回模型” 对应 Task 2、Task 3、Task 6、Task 7。
- “强依赖系统已安装 Git” 对应 Task 5、Task 8。
- “不做 Git 分发、凭证交互、流式输出、重试和大而全命令覆盖” 通过任务范围控制落实，未单独加实现任务，符合非目标。

无遗漏项。

### 2. Placeholder scan

- 未使用 `TODO`、`TBD`、`implement later` 等占位词。
- 每个代码步骤都给了明确代码或命令。
- 存在一处实现提醒：Task 3 中要求修正泛型结果类构造函数命名，这不是占位，而是防止抄写错误。

### 3. Type consistency

- `IGitCommandExecutor.ExecuteAsync` 在 Task 4 定义，在 Task 6 实现，签名一致。
- `IGitResultParser<TData>.Parse` 在 Task 2 定义，在 Task 6、Task 7 使用，签名一致。
- `GitCommandResult<TData>` 在 Task 3 定义，在 Task 6 使用，命名一致。
- `GitProcessRunResult` 在 Task 5 定义，在 Task 6 使用，命名一致。

发现一项已在正文修正的细节：

- `GitExecutableLocator` 不能只返回 `"git"` 字符串而不验证可调用性，因此 Task 5 已改为显式探测 `git --version`。
