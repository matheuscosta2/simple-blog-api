# Simple Blog API

A production-grade REST API for managing **blog posts** and their **comments**, built for the
Prosigliere backend coding challenge. A `BlogPost` has a title and content and can have many
`Comment`s.

The solution is built with **.NET 9** following **Clean Architecture**, **CQRS-style request
handling with MediatR**, **FluentValidation**, **EF Core (SQL Server)** and **Serilog**, with
**explicit hand-written mapping** (no AutoMapper) and both **unit** and **integration** test suites.

---

## Table of contents

- [Architecture](#architecture)
- [Endpoints](#endpoints)
- [Getting started](#getting-started)
- [Running the tests](#running-the-tests)
- [Project decisions](#project-decisions)
- [Roadmap / next steps](#roadmap--next-steps)

---

## Architecture

The code is organized in four layers plus tests, with dependencies pointing inward
(API → Application → Infrastructure → Domain):

```
src/
  SimpleBlogApi.Domain          Entities, base types, exceptions, repository contracts
  SimpleBlogApi.Application      Commands, handlers, validators, manual mappers, DTOs, results, DI
  SimpleBlogApi.Infrastructure   EF Core DbContext, configurations, repositories, migrations
  SimpleBlogApi                  Web API: controllers, middleware, Program, config extensions
tests/
  SimpleBlogApi.Tests            Unit tests (handlers, validation behavior, mappers)
  SimpleBlogApi.IntegrationTests End-to-end tests over the real HTTP pipeline (EF in-memory)
```

Key building blocks:

- **MediatR** – each operation is a `Command` handled by a single-responsibility `Handler`.
- **ValidationBehavior** – a MediatR pipeline behavior runs FluentValidation before each handler;
  failures become a `400` with a uniform error body.
- **Repository pattern** – `IBlogPostRepository` / `ICommentRepository` abstract persistence; the
  post repository eager-loads comments to avoid N+1 and computes comment counts.
- **Manual mapping** – explicit extension methods (`ToCommand`, `ToEntity`, `ToResult`, `ToDTO`)
  translate between layers; every field translation is compile-time checked and unit tested.
- **ExceptionMiddleware** – maps exceptions to status codes (`BlogPostNotFoundException` → 404,
  `ValidationException` → 400, otherwise 500) and a consistent `ErrorResponseDTO`.

See [`docs/spec.md`](docs/spec.md) for the full specification and
[`docs/pitch-en.md`](docs/pitch-en.md) / [`docs/pitch-pt.md`](docs/pitch-pt.md) for the rationale
behind each decision.

## Endpoints

The API is versioned under `/api/v1`. The challenge phrases the routes as `/api/posts`; the
versioned form satisfies the same four operations and is the production convention.

| Method | Route                          | Description                                            | Success |
|--------|--------------------------------|--------------------------------------------------------|---------|
| GET    | `/api/v1/posts`                | List posts (paged) with title and comment count        | 200/204 |
| POST   | `/api/v1/posts`                | Create a post                                          | 201     |
| GET    | `/api/v1/posts/{id}`           | Get a post detail with its content and comments        | 200/404 |
| POST   | `/api/v1/posts/{id}/comments`  | Add a comment to a post                                | 201/404 |

Pagination query parameters: `_page` (default `1`) and `_size` (default `10`, max `100`).

## Getting started

### Prerequisites

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (for SQL Server) — **or** an existing SQL Server instance

The connection string is read from the `SQLSERVER_CONNECTION_STRING` environment variable.

### Option A — Run everything with Docker Compose

```bash
docker compose up --build
```

This starts SQL Server and the API. Once healthy, the API is available at:

- Swagger UI: http://localhost:8080/swagger

### Option B — Run the API locally against a SQL Server container

1. Start only SQL Server:

   ```bash
   docker compose up -d sqlserver
   ```

2. Run the API (the connection string is preconfigured in `launchSettings.json`):

   ```bash
   dotnet run --project src/SimpleBlogApi
   ```

3. Open Swagger UI at the URL printed in the console (e.g. http://localhost:5117/swagger).

The database schema is created automatically on startup via EF Core migrations.

### Quick smoke test with curl

```bash
BASE=http://localhost:5117/api/v1   # or http://localhost:8080/api/v1 with compose

# Create a post
curl -s -X POST "$BASE/posts" -H "Content-Type: application/json" \
  -d '{"title":"Hello world","content":"My first post"}'

# Add a comment (replace 1 with the returned id)
curl -s -X POST "$BASE/posts/1/comments" -H "Content-Type: application/json" \
  -d '{"content":"Nice post!","author":"Jane"}'

# List posts (with comment counts)
curl -s "$BASE/posts"

# Get post detail (with comments)
curl -s "$BASE/posts/1"
```

## Running the tests

```bash
# Everything
dotnet test

# Unit tests only
dotnet test tests/SimpleBlogApi.Tests

# Integration tests only (use an in-memory database, no SQL Server needed)
dotnet test tests/SimpleBlogApi.IntegrationTests
```

The integration tests boot the real API in-process with `WebApplicationFactory` and an EF Core
in-memory database, so they require neither Docker nor SQL Server.

## Project decisions

A short summary (full reasoning in [`docs/pitch-en.md`](docs/pitch-en.md)):

- **Clean Architecture + MediatR** keeps business logic decoupled from the web and persistence and
  scales cleanly as endpoints grow.
- **Manual mapping over AutoMapper** trades a little boilerplate for compile-time safety,
  zero reflection at runtime, easier debugging and fully testable mappings.
- **Repository pattern + EF Core** abstracts persistence and keeps handlers easy to unit test.
- **FluentValidation in a pipeline behavior** centralizes input validation and keeps controllers thin.
- **SQL Server** matches a common enterprise stack; migrations run automatically on startup.

## Roadmap / next steps

If this were taken further, the next steps would be:

- **Authentication & authorization** (JWT / OAuth) and comment ownership.
- **Richer pagination metadata** (next/prev links) and cursor-based paging for large datasets.
- **Soft deletes and update/delete endpoints** for posts and comments.
- **Caching** (e.g. output/`IMemoryCache`/Redis) for hot read paths like the post list.
- **Rate limiting** and request size limits to protect the API.
- **Observability**: structured logs already in place; add OpenTelemetry tracing and health checks.
- **CI/CD**: GitHub Actions to build, test and publish the container image.
- **Resilience**: retry/backoff for transient SQL errors via `EnableRetryOnFailure`.
