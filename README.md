# StreamAndDefer

A .NET 8 GraphQL API demo built with [Hot Chocolate](https://chillicream.com/docs/hotchocolate) that showcases the `@defer` and `@stream` directives — and demonstrates a potential bug where the scoped `IServiceProvider` is disposed before `IAsyncEnumerable` resolvers finish executing when using `@stream`.

## The Issue: Disposed Service Provider with `@stream` and `IAsyncEnumerable`

When a resolver returns `IAsyncEnumerable<T>` and the client uses the `@stream` directive, the scoped `IServiceProvider` (and its scoped services) is disposed **before the resolver is even executed**. This means any scoped service injected via `[Service]` into the resolver will already be in a disposed state when the resolver begins running.

This can be reproduced with the following query:

```graphql
query DeferAndStream {
  book {
    title
    streamedMessages @stream {
      message
    }
  }
}
```

The `GetStreamedMessagesAsync` resolver on `Book` accepts a scoped `SomeService` via `[Service]` injection. `SomeService` implements `IDisposable` and tracks its own disposal state. When the query executes, the streamed messages will report `IsDisposed: True`, showing that the service provider scope was already torn down before the resolver began executing.

This repository serves as a minimal reproduction case for this potential bug/regression in the Hot Chocolate SDK.

## What It Demonstrates

- **Disposed service provider during `@stream`** — Scoped services are disposed before `IAsyncEnumerable` resolvers complete
- **`@defer`** — Defer expensive fields so the client gets the initial response immediately, with deferred data arriving as patches
- **`@stream`** — Stream list items incrementally as they become available via async enumerables
- **Subscriptions** — Real-time updates using in-memory topic-based pub/sub
- **Instrumentation** — Custom execution event listener and middleware that log multipart response chunks to the console

## Project Structure

```
├── Program.cs                          # App entry point & GraphQL configuration
├── Types/
│   ├── Query.cs                        # Root query (GetBook)
│   ├── Book.cs                         # Book type with deferred/streamed fields
│   ├── Author.cs                       # Author record
│   └── Subscription.cs                 # QueryExecuted subscription
├── Instrumentation/
│   └── ExecutionEventListener.cs       # Logs defer/stream execution events
└── Request.Middleware/
    └── MultiPartTrackingMiddleware.cs  # Logs multipart response chunks
```

## Getting Started

### Option 1: Docker Compose (recommended)

The only prerequisite is [Docker](https://docs.docker.com/get-docker/).

```bash
docker compose up --build
```

Open the GraphQL sandbox at **http://localhost:5095/graphql**.

To stop:

```bash
docker compose down
```

### Option 2: .NET CLI

Requires the [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later.

```bash
dotnet run
```

Open the GraphQL sandbox at **http://localhost:5095/graphql**.

## Example Queries

### @defer

Returns `title` and `author` immediately, then patches in `getLongRunningMessage` after a 2-second delay:

```graphql
query {
  getBook {
    title
    author {
      name
    }
    ... @defer {
      getLongRunningMessage
    }
  }
}
```

### @stream

Streams messages incrementally (4 messages over ~8 seconds):

```graphql
query {
  getBook {
    title
    getStreamedMessages @stream {
      message
    }
  }
}
```

### Subscription

```graphql
subscription {
  queryExecuted {
    message
  }
}
```

## Console Output

As requests execute, the console shows detailed logs for each multipart response chunk — first payload, subsequent patches, and stream completion.

## Tech Stack

- **.NET 8.0** with C# preview features
- **HotChocolate.AspNetCore** v15.1.10
