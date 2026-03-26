# StreamAndDefer

A .NET 8 GraphQL API demo built with [Hot Chocolate](https://chillicream.com/docs/hotchocolate) that showcases the `@defer` and `@stream` directives — enabling incremental, streaming responses from a GraphQL server.

## What It Demonstrates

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
