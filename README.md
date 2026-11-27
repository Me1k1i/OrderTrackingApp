# OrderTrackingApp

Web application for creating, managing, and tracking orders in real time.

## Stack

ASP.NET Core 8 Web API, Entity Framework Core 8, PostgreSQL 17 and RabbitMQ 4. The React and TypeScript frontend uses Vite, React Router, Zustand and Server-Sent Events.

## Run locally

Install Docker with Compose v2 and Linux container support. From the repository root, copy the example settings once and start the services.

```sh
cp .env.example .env
docker compose up -d
```

Compose installs the locked dependencies. The API applies database migrations on startup. Open the [application](http://localhost:5173) or [Swagger UI](http://localhost:5173/swagger/index.html). Stop the services with `docker compose down`.

In Development, every API start with demo seeding enabled deletes all orders, including orders created through the UI or API, and replaces them with 20 randomized orders in one transaction. Existing order IDs are never reassigned. To keep your orders, set `SEED_DEMO_ORDERS=false` in `.env` before running `docker compose up -d`. When running the API directly, set `SeedDemoOrders` to `false`. Outside Development the API skips demo seeding.

## Traces

With Compose running, open [Jaeger](http://localhost:16686), select **OrderTrackingApp** and click **Find Traces**. Open an order in one tab and change its status in another to see the HTTP request, database call, RabbitMQ delivery and SSE notification in one trace. The SSE connection itself appears when the client disconnects.

Compose exports spans over OTLP/gRPC to `http://jaeger:4317`. Set `TRACING_ENABLED=false` to disable tracing or `TRACING_ENDPOINT` to use a different endpoint. Local Jaeger stores traces in memory.

## Daily payments SQL example

Use SQL Server 2022 or later with database compatibility level 160 or higher. From the `sql` directory, run the example against an empty scratch database with integrated authentication.

```sh
sqlcmd -S <server> -d <database> -E -b -i example.sql
```

The script creates the sample table and function, runs both examples and rolls back its changes. To install just the function against an existing `client.Payments` table, run `daily-payments.sql`.
