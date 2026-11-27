# OrderTracking

Web application for creating, managing, and tracking orders in real time.

## Stack

- Backend: .NET 8, ASP.NET Core Web API with controllers, EF Core 8, Npgsql, RabbitMQ.Client, Swagger.
- Frontend: React, TypeScript (strict), Vite, React Router, Zustand, ESLint, Prettier. Browser APIs: Fetch and EventSource (SSE).
- Infrastructure: PostgreSQL 17 and RabbitMQ 4.

## Requirements

Docker Engine with Docker Compose v2 or later, running Linux containers.

## Local development

From the repository root, copy the local development credentials once:

```sh
cp .env.example .env
```

Start all services and install the locked NuGet and npm dependencies:

```sh
docker compose up
```

Open [OrderTracking](http://localhost:5173) or [Swagger UI](http://localhost:5173/swagger/index.html).

To stop the services:

```sh
docker compose down
```
