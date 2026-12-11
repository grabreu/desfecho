# Desfecho

[![pipeline](https://github.com/grabreu/desfecho/actions/workflows/pipeline.yml/badge.svg?branch=main)](https://github.com/grabreu/desfecho/actions/workflows/pipeline.yml)
[![NuGet](https://img.shields.io/nuget/v/Desfecho.svg?logo=nuget&label=Desfecho)](https://www.nuget.org/packages/Desfecho)
[![NuGet](https://img.shields.io/nuget/v/Desfecho.AspNetCore.svg?logo=nuget&label=Desfecho.AspNetCore)](https://www.nuget.org/packages/Desfecho.AspNetCore)
[![License](https://img.shields.io/github/license/grabreu/desfecho)](LICENSE)

A simple and lightweight Result pattern implementation for .NET.

```bash
dotnet add package Desfecho
dotnet add package Desfecho.AspNetCore
```

Docs: [`adr`](docs/adr).

## Usage

```cs
public Result<TodoItem> CompleteTodoItem(Guid id)
{
    var todoItem = _todoItems.Find(id);

    if (todoItem is null)
    {
        return Result.NotFound($"Todo item '{id}' was not found.");
    }

    todoItem.Complete();
    return todoItem;
}

app.MapPost("/todo-items/{id}/complete", (Guid id, TodoItemService service) =>
    service.CompleteTodoItem(id).ToOk());
```

## Commands

```bash
# checks
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
dotnet format --verify-no-changes --severity info
```

## Deploy

Versioning, changelog and NuGet publish are automated by [release-please](https://github.com/googleapis/release-please): merges to `main` update a release PR from Conventional Commits, and merging it tags the release and publishes the affected packages to NuGet. Each package is versioned independently.

## License

Licensed under the [MIT License](LICENSE).
