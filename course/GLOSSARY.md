# Glossary for COMP M205-1

Canonical words for this course. Lessons use these and not their near-synonyms.

## Terms

**ენა (C#)**:
The language a program is written in.
_Avoid_: .NET, Visual Studio, when you mean the language

**პლატფორმა (.NET)**:
The runtime and libraries that build and run that program.
_Avoid_: Core, when you mean a new project. Framework, when you mean today's .NET

**რედაქტორი (IDE)**:
The program where the text is written. Visual Studio, Rider, VS Code, and Cursor are editors.
_Avoid_: გარემო, for the editor. That word is already doing too much

**SDK**:
The install a developer needs in order to create and build. It includes the runtime.
_Avoid_: Runtime, when `dotnet new` must work

**Runtime**:
The install that only runs a built program.
_Avoid_: SDK

**LTS**:
A release with three years of patches. Even-numbered releases are LTS.
_Avoid_: "the stable one." STS is the same quality with a shorter clock

**STS**:
A release with two years of patches. Odd-numbered releases are STS.
_Avoid_: Current

**სამიზნე (TargetFramework)**:
The `net10.0` or `net8.0` line in the project file. It chooses the platform and the default C# version.
_Avoid_: LangVersion latest

**პირველადი კონსტრუქტორი (primary constructor)**:
Constructor parameters written on the type name. On a class they are parameters, not properties, until the class assigns them.
_Avoid_: record, when you mean an ordinary class

**კოლექცია კვადრატულ ფრჩხილებში (collection expression)**:
The `[...]` form. The type on the left decides which collection is created. `..` spreads another collection into it.
_Avoid_: array initializer, for this syntax

**CI**:
Building and testing on every change to the shared code.
_Avoid_: deploy, CD

**CD**:
CI plus taking a build that passed and running it in an environment.
_Avoid_: CI

**workflow**:
The YAML file that describes the steps. In GitHub it lives in `.github/workflows/`.
_Avoid_: pipeline, for the file. Jenkins calls the file a pipeline too. There the filename is `Jenkinsfile`

**pipeline**:
A run of that file: the steps actually executing.
_Avoid_: workflow, for the run

## Architecture

**SRP**:
A type has one reason to change.
_Avoid_: one method, one file

**OCP**:
A module can gain behavior by adding a type, while the code that is already right stays unedited.
_Avoid_: never edit anything

**LSP**:
An implementation of an interface must not surprise the code that uses the interface.
_Avoid_: inheritance, when you mean any subtype

**ISP**:
An interface stays small enough that a caller does not depend on methods it does not use.
_Avoid_: one method per interface, as a goal

**DIP**:
High-level code depends on an abstraction. The concrete type implements that abstraction and stays outside.
_Avoid_: dependency injection, when you mean the direction of the arrow

**Dependency Injection**:
The object a class needs arrives through the constructor. The class does not construct it.
_Avoid_: service locator, `new` of a collaborator

**IoC**:
Some outer code builds the object graph. The class being called does not.
_Avoid_: Dependency Injection, when you mean the whole inversion. DI is the technique. IoC is the result

**კონტეინერი (IServiceProvider)**:
The object that creates registered services and passes them to constructors.
_Avoid_: Docker, server, host

**composition root**:
The one place that registers concrete types. In this course it is `Program.cs`.
_Avoid_: the service class, the test that passes a store by hand

**transient**:
A new instance on every request from the container.
_Avoid_: scoped, singleton

**scoped**:
One instance for a scope. In a web app the scope is one request.
_Avoid_: singleton, transient

**singleton**:
One instance for the life of the container.
_Avoid_: static, when you mean a registered service

**MVC**:
Model, view, and controller. The view and the controller depend on the model.
_Avoid_: MVVM

**MVVM**:
Model, view, and view model. The view knows the view model. The view model does not know the view.
_Avoid_: MVC, code-behind

**Clean Architecture**:
Business rules sit in the center. Source dependencies point inward.
_Avoid_: a four-project template, when you mean the dependency rule

**dependency rule**:
Code in an inner circle does not name a type from an outer circle.
_Avoid_: layer, when the direction is missing

## Windows UI

**WinForms**:
A Windows-only window whose click handler sets control properties in code.
_Avoid_: WPF, when you mean the form

**WPF**:
A Windows-only XAML window. The view binds to a view model. Not deprecated.
_Avoid_: WinUI, .NET Framework, when you mean today's WPF

**XAML**:
The markup file that describes a window.
_Avoid_: HTML

**binding**:
A control property that reads a view model property and updates when that property changes.
_Avoid_: assigning `label.Text` in the click handler

**code-behind**:
The C# file paired with a XAML or WinForms view. It may set `DataContext`. It does not own the average.
_Avoid_: view model

**WinUI**:
WinUI 3, the native Windows UI in the Windows App SDK. Namespace `Microsoft.UI.Xaml`. The recommendation for a new general-purpose Windows desktop app.
_Avoid_: UWP, WinUI 2

**UWP**:
The older packaged Windows app model. Its controls are WinUI 2, namespace `Windows.UI.Xaml`. Not formally deprecated. Not the start of a new general-purpose desktop app.
_Avoid_: WinUI 3, deprecated

**MAUI**:
One C# and XAML UI for Android, iOS, Mac Catalyst, and Windows. On Windows the window is WinUI 3. Linux is not an official target.
_Avoid_: WPF on a Mac

**Uno Platform**:
WinUI XAML on Windows, macOS, Linux, iOS, Android, and the browser. The window stays consistent across those systems.
_Avoid_: MAUI, when the target is Linux

**Avalonia**:
A cross-platform .NET UI closer to WPF. It draws its own controls with Skia, including on Linux.
_Avoid_: WinUI, when you mean the same control on every system

**Fluent Design System**:
The Windows design language. WinUI controls carry it. A color that must follow the theme is a theme resource.
_Avoid_: `ForeColor` or a hex color chosen in the click handler

**PropertyChanged**:
The event a view model raises so a binding can refresh one named property.
_Avoid_: naming a label, button, or window

## Async

**await**:
The point where a method pauses until a job finishes, and the thread can do other work.
_Avoid_: `.Result`, `.Wait()`, `Thread.Sleep`

**Task**:
The object that represents a job which finishes later.
_Avoid_: thread, when you mean the job

**WhenAll**:
One await for several jobs that have already been started.
_Avoid_: three awaits in a row, when the jobs do not depend on each other

**Parallel.ForEach**:
A synchronous loop split across the cores of this machine.
_Avoid_: `async` lambda. That body returns a `Task` which `Parallel.ForEach` does not await

**Parallel.ForEachAsync**:
A loop whose body is asynchronous, and which waits for every body.
_Avoid_: `Parallel.ForEach`, when the body awaits

**ValueTask**:
A job that is often already finished. The caller awaits one instance once.
_Avoid_: the default return type. That remains `Task`

**Span**:
A window over existing memory. It is a `ref struct`.
_Avoid_: a copy, a class field, a value kept across `await`

## Cloud

**isolated worker**:
The separate process that runs a new C# Azure Function.
_Avoid_: in-process. Support for that model ended on 10 November 2026

**image**:
The built program that `docker build` leaves behind.
_Avoid_: container, for the file

**container**:
One run of an image.
_Avoid_: კონტეინერი. In this course that word is `IServiceProvider`

**Pod**:
The smallest thing Kubernetes runs. The usual Pod wraps one container.
_Avoid_: Deployment, when you mean the single running copy

**Deployment**:
The Kubernetes object that keeps the number of Pods you wrote.
_Avoid_: image

**microservice**:
A service that owns one business capability and its own data.
_Avoid_: a class, when you mean a process with its own database

**API Gateway**:
The one address a client calls. It routes that call to a service.
_Avoid_: the service's own URL, when the client is the caller

## Data

**EF Core**:
The library where the class is the source and EF writes the SQL.
_Avoid_: Dapper, when the class is the source

**tracking**:
EF remembering an object so `SaveChanges` can write the fields that changed.
_Avoid_: `AsNoTracking`, when you intend to save

**AsNoTracking**:
A read that does not remember the object. A later edit is not saved.
_Avoid_: tracking, when the screen only displays the row

**Dapper**:
The library where the SQL is the source and Dapper fills the object.
_Avoid_: EF Core, when you wrote the SQL

**CQRS**:
A split between a command that changes data and a query that does not.
_Avoid_: a second database. This course keeps one SQLite file

**MongoDB**:
A store of documents. Two documents in one collection need not share every field.
_Avoid_: a table, when the shape varies

**Redis**:
A store of keys. A cache entry can expire. The kept copy stays in SQLite.
_Avoid_: the only copy of a grade

## Files

**PipeReader**:
The reader that takes bytes from a stream in pieces and hands back a buffer.
_Avoid_: `File.ReadAllLines`, when the bytes arrive in pieces

**AdvanceTo**:
The call that tells `PipeReader` which bytes were consumed and which were examined.
_Avoid_: using `Buffer` after this call

**blob**:
One object in Azure Blob Storage: the bytes and the name.
_Avoid_: container, storage account

**S3 object**:
One file in an S3 bucket. The key is its name in that bucket.
_Avoid_: blob, when you mean S3

**DFS**:
A distributed file system. One path can lead to a folder on another server.
_Avoid_: a local path, when you mean the namespace

**CID**:
The IPFS name of content. The same bytes give the same CID. The CID does not say where the bytes sit.
_Avoid_: a file path, a URL
