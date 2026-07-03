# GitSdk.Core

`GitSdk.Core` 是一个基于系统 Git CLI 的 .NET 类库，目标是提供一层轻量、可复用的 Git 执行内核。当前仓库仍处于早期阶段，已经具备通用命令执行模型，并包含一个最小的 `git --version` 示例命令。

## 当前能力

- 通过 `GitCommandRequest` 描述 Git 子命令、参数、工作目录和超时
- 通过 `IGitCommandExecutor` 异步执行命令
- 通过 `GitCommandResult` / `GitCommandResult<TData>` 统一返回退出码、标准输出、标准错误和耗时
- 通过 `IGitResultParser<TData>` 支持结构化解析
- 提供 `GitVersionCommand` 作为最小高层命令示例

## 快速开始

### 前置条件

- 已安装 .NET 10 SDK
- 当前系统可直接调用 `git`

### 构建

```bash
dotnet build git-sdk-core.csproj
```

项目启用了 `GeneratePackageOnBuild`，构建时会同时生成 NuGet 包。

### 最小示例

```csharp
using GitSdk.Core.Models;
using GitSdk.Core.GitSdk.Core.Services;

var executor = new GitCommandExecutor();
var request = new GitCommandRequest(
    "status",
    new[] { "--short" },
    workingDirectory: "/path/to/repo");

var result = await executor.ExecuteAsync(request);

Console.WriteLine(result.CommandText);
Console.WriteLine(result.StandardOutput);
Console.WriteLine(result.StandardError);
Console.WriteLine(result.Succeeded);
```

`GitVersionCommand` 当前也可作为结构化解析示例，但仓库还没有形成完整的高层命令 API 集合。

## 当前状态与限制

- 强依赖系统已安装的 Git，不负责下载、分发或凭证交互
- 当前没有独立测试项目；`dotnet test` 可执行，但仓库里暂无测试用例
- 高层命令覆盖很少，当前只有 `git --version` 示例
- 命名空间仍在整理中，部分实现类型目前位于 `GitSdk.Core.GitSdk.Core.*`
- 以底层执行内核为主，暂不提供流式输出、自动重试或完整 Git 命令封装

## 项目结构

```text
GitSdk/
  Core/
    Abstractions/
    Commands/
    Exceptions/
    Infrastructure/
    Models/
    Services/
doc/
docs/
```

- `GitSdk/Core`：核心源码
- `docs/superpowers/`：设计文档与实现计划
- `doc/`：补充性中文记录

## 开发与贡献

常用命令：

```bash
dotnet build git-sdk-core.csproj
dotnet test
dotnet pack -c Release git-sdk-core.csproj
```

提交信息当前采用 Conventional Commits 风格，例如 `feat:`、`docs:`、`chore:`。如果你要扩展公共 API，建议同时更新 `README.md`、相关设计文档，并补上明确的验证步骤。
