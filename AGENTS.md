# Repository Guidelines

## 项目结构与模块组织
本仓库当前是一个单项目 .NET 类库，入口文件是 `git-sdk-core.csproj`，目标框架为 `net10.0`。核心源码位于 `GitSdk/Core`，按职责拆分为 `Abstractions`、`Commands`、`Infrastructure`、`Models`、`Services`、`Exceptions`。设计与计划文档放在 `docs/superpowers/`，补充性中文笔记在 `doc/`。`bin/` 和 `obj/` 为构建产物，不应手工修改。

## 构建、测试与开发命令
使用 `dotnet` CLI：

```bash
dotnet build git-sdk-core.csproj
dotnet test
dotnet pack -c Release git-sdk-core.csproj
```

`dotnet build` 会编译类库，并因当前项目启用了 `GeneratePackageOnBuild` 同时生成 NuGet 包。`dotnet test` 目前可执行，但仓库里还没有独立测试项目；新增测试后应保持该命令可直接运行。`dotnet pack -c Release` 用于发布前验证打包结果。

## 代码风格与命名约定
保持现有 C# 风格：4 空格缩进、文件作用域命名空间、开启 `nullable` 与 `implicit usings`。类型名、方法名、属性名使用 PascalCase；接口以前缀 `I` 命名，如 `IGitCommandExecutor`；异步方法以 `Async` 结尾。新增文件应与命名空间和目录一致，例如 `GitSdk/Core/Services/GitCommandExecutor.cs` 对应 `...Services` 命名空间。

## 测试指南
当前仓库未包含测试工程，因此提交涉及行为变更时，至少要补充可复现的手工验证步骤，例如执行 `dotnet build`、调用相关 Git 命令路径、说明预期输出。若引入测试，请新建独立测试项目，例如 `GitSdk.Core.Tests`，并按源码目录镜像组织测试文件，如 `Services/GitCommandExecutorTests.cs`。

## 提交与 Pull Request 约定
现有提交历史采用 Conventional Commits 风格，例如 `feat:`、`docs:`。继续使用简短前缀加目的描述，避免模糊信息。提交 PR 时请说明变更目的、受影响模块、验证方式；如果改动公共 API、包元数据或命令行为，附上示例输入输出或调用片段。

## 配置与发布提示
修改打包相关配置时，检查 `PackageId`、`Version`、`README.md` 打包项和项目地址是否一致。仓库依赖系统安装的 Git；任何依赖 Git 可执行文件的功能变更，都应明确说明对环境的要求。
