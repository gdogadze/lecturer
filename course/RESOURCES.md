# Modern .NET course resources

## Knowledge

- [Article: .NET implementations (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/fundamentals/implementations)
  The three implementations: modern .NET, .NET Framework, and Mono. Use for: week 1, whenever a student treats those names as one product.
- [Policy: .NET and .NET Core support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
  Release type, support length, and end-of-support dates. Last updated 8 September 2026. Use for: which version a new project targets. Re-check before a later semester.
- [Article: Choose between .NET and .NET Framework for server apps](https://learn.microsoft.com/en-us/dotnet/standard/choosing-core-framework-server)
  When an existing app stays on Framework. Use for: the "old Windows app" case, Web Forms, and Workflow.
- [Article: What's new in C# 12](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-12)
  Primary constructors, collection expressions, aliases, default lambda parameters. Use for: the syntax week 1 actually types.
- [Article: Configure C# language version](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/configure-language-version)
  Language version follows the target framework. Use for: why `net8.0` and `net10.0` do not default to the same C#.
- [Article: Install .NET on Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
  Visual Studio versus VS Code and the C# Dev Kit, and which Visual Studio version carries which SDK. Use for: the editor section.
- [Article: What is continuous integration](https://learn.microsoft.com/en-us/devops/develop/what-is-continuous-integration)
  Microsoft's definition: build and test on every commit. Use for: week 2's opening.
- [Article: What is continuous delivery](https://learn.microsoft.com/en-us/devops/deliver/what-is-continuous-delivery)
  CI plus automated deployment through environments. Use for: the one section on CD. The lab stops at CI.
- [Tutorial: Building and testing .NET (GitHub Docs)](https://docs.github.com/en/actions/tutorials/build-and-test-code/net)
  Where a workflow file lives, and the shape `checkout` → `setup-dotnet` → `dotnet test`. The sample versions on this page lag. Pin versions from the action README below.
- [README: actions/setup-dotnet](https://github.com/actions/setup-dotnet)
  Current action major, version syntax, and `dotnet-channel: LTS`. Use for: the workflow students commit.
- [Article: Build, test, and deploy .NET projects (Azure Pipelines)](https://learn.microsoft.com/en-us/azure/devops/pipelines/ecosystems/dotnet-core?view=azure-devops)
  The same job in Azure DevOps, including the `DotNetCoreCLI@2` task. Use for: the comparison, not a second lab.
- [Book chapter: Jenkins Pipeline](https://www.jenkins.io/doc/book/pipeline/)
  What a `Jenkinsfile` is. Use for: showing that Jenkins runs the same `dotnet test`.
- [Reference: dotnet format](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-format)
  `--verify-no-changes` fails when formatting would edit files. Use for: the code-quality check.
- [Article: GitHub Actions and .NET](https://learn.microsoft.com/en-us/dotnet/devops/github-actions-overview)
  Workflow, job, and step, and which `dotnet` commands belong in a step. Use for: vocabulary.
- [Article: Solid Relevance (Robert C. Martin)](https://blog.cleancoder.com/uncle-bob/2020/10/18/Solid-Relevance.html)
  One sentence each for SRP, OCP, LSP, ISP, and DIP, in the form this course repeats. Use for: week 3's definitions. The 1990s slogan "one method" is the thing this page corrects.
- [Article: The Clean Architecture (Robert C. Martin)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
  The dependency rule: source code dependencies point inward. Use for: why `GradingService` does not name `MemoryGradeStore`.
- [Article: Architectural principles (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles)
  Separation of concerns, single responsibility, and dependency inversion, with the arrow drawn. Use for: the same two principles in Microsoft's words.
- [Article: Common web application architectures (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
  Clean Architecture as the onion: core defines the interfaces, infrastructure implements them. Use for: the picture, not a four-project lab.
- [Article: Overview of ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0)
  Model, view, controller, and which of them reference the model. Use for: the map. The website itself is a later week.
- [Article: Model-View-ViewModel (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm)
  The view knows the view model. The view model does not know the view. Use for: week 3's naming. The window is week 4.
- [Article: Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
  DI as the technique for IoC, constructor injection, and `IServiceProvider`. Use for: the lab's vocabulary. Their sample uses the Generic Host. The container underneath is the same `IServiceCollection`.
- [Tutorial: Use dependency injection](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-usage)
  Transient is new every time, scoped changes with the scope, singleton is one instance. Use for: the lifetime table. Checked against package 10.0.13 on 19 October 2026.
- [Article: Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
  Prefer the built-in container. Captive dependency is a singleton holding a scoped service. Use for: why the lab's store is singleton and the service is transient, and why Autofac stays a name.
- [Article: Inversion of Control Containers and the Dependency Injection pattern (Martin Fowler)](https://martinfowler.com/articles/injection.html)
  Where the name "dependency injection" comes from, and constructor injection as the form this course types. Use for: the one sentence that separates DI from IoC.
- [FAQ: Windows developer FAQ](https://learn.microsoft.com/en-us/windows/apps/get-started/windows-developer-faq)
  Which window to start: WinUI 3 for a new general-purpose Windows desktop app, WPF and WinForms still supported, UWP not formally deprecated, MAUI on Windows is WinUI 3 underneath. Also names Microsoft Photos, Visual Studio, React Native for Desktop, and Blazor Hybrid. Use for: week 4's choice. Re-check before a later semester.
- [Video: What Is The BEST Windows UI Framework For Your Project](https://www.youtube.com/watch?v=vlrHb5sQk-8)
  Pros, limits, and the four questions that pick a framework. Use for: the shape of the week-4 talk. The March 2025 claim that WinForms has no dark mode is out of date on .NET 10.
- [Article: WinUI 3](https://learn.microsoft.com/en-us/windows/apps/winui/winui3/)
  The recommended native Windows UI. C# or C++, Windows 10 1809 and later, Fluent, DirectX. Use for: the WinUI section.
- [Article: Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/?view=netdesktop-10.0)
  A form, controls, and a handler for the user's action. Use for: the WinForms side of the comparison.
- [Article: What's new in WinForms for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
  `Application.SetColorMode` is no longer experimental. Dark mode is Windows 11 only and does not track a live theme change. Use for: correcting the 2025 video.
- [Article: WPF overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/?view=netdesktop-10.0)
  Resolution-independent, vector-based, hardware-accelerated XAML. Use for: the WPF side of the comparison.
- [Article: x:Bind markup extension](https://learn.microsoft.com/en-us/windows/apps/develop/platform/xaml/x-bind-markup-extension)
  WinUI compiled binding. Default mode is OneTime. Use for: why `Mode=OneWay` is in the one XAML line.
- [Article: Migrate from UWP to the Windows App SDK](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/migrate-to-windows-app-sdk/migrate-to-windows-app-sdk-ovw)
  UWP and WinUI 3 share XAML ideas and do not share a project. Use for: the one paragraph on migration.
- [Article: Design principles](https://learn.microsoft.com/en-us/windows/apps/design/design-principles)
  Effortless, Calm, Personal, Familiar, Complete + Coherent. Use for: the Fluent names.
- [Article: Typography in Windows](https://learn.microsoft.com/en-us/windows/apps/design/signature-experiences/typography)
  The Windows 11 type ramp. Use for: why a click handler does not pick a font size.
- [Article: XAML theme resources](https://learn.microsoft.com/en-us/windows/apps/design/style/xaml-theme-resources)
  `{ThemeResource}` updates when the theme changes. `{StaticResource}` does not. Use for: light, dark, and contrast.
- [Article: What is .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/what-is-maui?view=net-maui-10.0)
  One C# and XAML UI, four platforms. Use for: the MAUI definition.
- [Article: Supported platforms for .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/supported-platforms?view=net-maui-10.0)
  Minimum OS versions for `net-maui-10.0`. Checked 2 November 2026. Use for: the platform table. Re-check before a later semester.
- [Article: Handlers](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/handlers/?view=net-maui-10.0)
  A MAUI control maps to a native control. Use for: the one sentence on Android, iOS, and macOS.
- [Policy: .NET MAUI support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/maui)
  MAUI's support clock is not the .NET clock, because of Xcode and the Android SDK. Use for: why the lesson does not copy the .NET LTS date onto MAUI.
- [Page: .NET desktop frameworks](https://dotnet.microsoft.com/en-us/apps/desktop)
  Official blurbs for MAUI, WinUI, and Uno. Use for: Uno's target list.
- [Site: Avalonia](https://avaloniaui.net/)
  The WPF-like cross-platform UI, including Linux. Use for: the Avalonia paragraph.
- [Article: Asynchronous programming scenarios (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-scenarios)
  WhenAll, ValueTask, and the table that replaces `.Result` and `Thread.Sleep` with `await`. Use for: week 5's opening.
- [Article: Async return types (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-return-types)
  `Task` for a method with no value, `async void` only for an event handler. Use for: the console method's return type.
- [Article: Task Parallel Library (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/task-parallel-library-tpl)
  `Task` and `Parallel` as one library. Use for: the name TPL.
- [Article: How to write a simple Parallel.ForEach loop (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/how-to-write-a-simple-parallel-foreach-loop)
  A synchronous loop across cores. Use for: `Interlocked.Increment`.
- [API: Parallel.ForEachAsync (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync)
  The loop that waits for an asynchronous body. Use for: why an `async` lambda does not belong in `Parallel.ForEach`.
- [API: ValueTask&lt;TResult&gt; (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1?view=net-10.0)
  Await once. Call `AsTask` once if the result is needed again. Use for: the cache hit.
- [Rule: CA2012 (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca2012)
  Do not store a `ValueTask` and await it twice. Use for: the quiz.
- [Article: ref struct types (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct)
  From C# 13 a `ref struct` cannot share a block with `await`. Use for: CS4007. Checked by compiling on .NET 10, 23 November 2026.
- [Article: Guide for running C# Azure Functions in an isolated worker process (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
  Isolated worker, .NET 10, and the Linux Consumption limit. Use for: weeks 6 and 7. In-process support ended 10 November 2026.
- [Page: Lambda runtimes (AWS)](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtimes.html)
  `dotnet10`, deprecation 14 November 2028. Use for: the runtime name. The handler page still mentions `dotnet8` in its setup paragraph.
- [Page: Define Lambda handler in C# (AWS)](https://docs.aws.amazon.com/lambda/latest/dg/csharp-handler.html)
  `Assembly::Namespace.Class::Method`. Use for: the handler string.
- [Article: Introduction to .NET and Docker (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/docker/introduction)
  Container port 8080 since .NET 8. Use for: why the image is not on port 80.
- [Article: Run an ASP.NET Core app in Docker (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0)
  `sdk:10.0` to build, `aspnet:10.0` to run. Use for: the Dockerfile.
- [Page: Pods (Kubernetes)](https://kubernetes.io/docs/concepts/workloads/pods/)
  The smallest deployable unit. Use for: the Pod sentence.
- [Page: Deployments (Kubernetes)](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
  Desired Pod count, and the nginx YAML the grades file copies. Use for: `replicas`.
- [Article: Microservices architecture style (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/microservices)
  Small autonomous services, one business capability each. Use for: the definition.
- [Article: API gateway pattern (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/architect-microservice-container-applications/direct-client-to-microservice-communication-versus-the-api-gateway-pattern)
  One client address, and why one gateway for every service becomes a monolith. Use for: the gateway section.
- [Article: Overview of YARP (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview?view=aspnetcore-10.0)
  The .NET reverse proxy. Use for: the two method names. The lab does not configure it.
- [Article: Getting started with EF Core (Microsoft Learn)](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
  SQLite, `DbContext`, `SaveChangesAsync`. Use for: week 9's write.
- [Article: Create and Drop APIs (Microsoft Learn)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/ensure-created)
  `EnsureCreatedAsync` for a prototype. It does not combine with migrations. Use for: why the lab deletes `grades.db`.
- [Article: Tracking vs. no-tracking queries (Microsoft Learn)](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
  A tracked edit is saved. `AsNoTracking` is for a read-only result. Use for: why Dapper still reads 90.
- [Repository: Dapper (DapperLib)](https://github.com/DapperLib/Dapper)
  SQL in, objects out. Use for: `QuerySingleAsync`. Version 2.1.100 checked 23 November 2026.
- [Article: Implement reads in a CQRS microservice (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/cqrs-microservice-reads)
  Dapper on the query side. Use for: the split, with one database in this lab.
- [Pattern: CQRS (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
  Commands change data. Queries do not. Use for: the name.
- [Article: Caching in .NET (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/core/extensions/caching)
  `AddStackExchangeRedisCache` and `SetStringAsync` with an expiration. Use for: Redis as a copy, not the only copy.
- [Quickstart: Azure DocumentDB .NET (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/documentdb/quickstart-dotnet)
  The `MongoDB.Driver` package. Use for: the document call. The room does not start a server.
- [Article: System.IO.Pipelines (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/standard/io/pipelines)
  Why a stream read needs a leftover buffer, and how `PipeReader`, `AdvanceTo`, and `CompleteAsync` replace that loop. Included in the .NET 10 shared framework. Use for: weeks 12 and 13. Checked 21 December 2026: the lab prints 2.
- [API: PipeReader (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipelines.pipereader?view=net-10.0)
  `Create(Stream)`, `ReadAsync`, `AdvanceTo`, `CompleteAsync`. Use for: the lab method names.
- [Article: Introduction to Azure Blob Storage (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blobs-introduction)
  Storage account, container, and blob. Use for: the three names. The room does not create an account.
- [Article: Upload a blob with .NET (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-upload)
  `BlobClient.UploadAsync`. Use for: the one Azure call. Package `Azure.Storage.Blobs` 12.30.2, checked 21 December 2026.
- [Article: What is Amazon S3? (AWS)](https://docs.aws.amazon.com/AmazonS3/latest/userguide/Welcome.html)
  Bucket, object, and key. Use for: the three S3 names.
- [Package: AWSSDK.S3 (NuGet)](https://www.nuget.org/packages/AWSSDK.S3)
  `PutObjectAsync` and `TransferUtility`. Version 4.1.100.2, checked 21 December 2026. The room does not create an AWS account.
- [Article: DFS Namespaces overview (Microsoft Learn)](https://learn.microsoft.com/en-us/windows-server/storage/dfs-namespaces/dfs-overview)
  One namespace path, folder targets on other servers. Use for: the DFS section. The room does not install the role.
- [Article: Content Identifiers (IPFS Docs)](https://docs.ipfs.tech/concepts/content-addressing/)
  A CID names content, not a location. The same bytes give the same CID. Use for: the IPFS section. The room does not start a node.
- [Article: How IPFS works (IPFS Docs)](https://docs.ipfs.tech/concepts/how-ipfs-works/)
  Content addressing, routing, and transfer. Use for: the one sentence that a CID is not a file path.

## Wisdom (Communities)

- [r/dotnet](https://www.reddit.com/r/dotnet/)
  Working .NET developers. Use for: "does this project shape make sense?" after a student has a building repo, and for which of WinUI, WPF, and MAUI fits once the student has said Windows-only or four platforms.
- [r/csharp](https://www.reddit.com/r/csharp/)
  Language questions. Use for: a C# 12 form that compiled but still looks wrong.
- [.NET community page](https://dotnet.microsoft.com/en-us/platform/community)
  Microsoft's own list of live and forum communities. Use for: finding a current Discord or meetup rather than inventing one.
- [Microsoft Q&A, .NET](https://learn.microsoft.com/en-us/answers/tags/19/dotnet)
  Moderated questions against the docs. Use for: SDK install and support-policy arguments.

## Gaps
- A current Georgian textbook that uses the `dotnet` SDK and top-level statements. The Georgian companion the week-1 deck mentions is on Visual Studio 2019 and shows `Main`. Lesson 1 says that out loud.
- A single official page that compares GitHub Actions, Azure Pipelines, and Jenkins for .NET. The comparison in lesson 2 is assembled from the three primary docs above.
- A single official page that names a famous WinForms product the way the FAQ names Visual Studio for WPF and Photos for WinUI 3. The lesson says internal tools and the control market, and does not invent a product.
