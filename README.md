# 🛡️ Insurance Platform — Demo

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20%2B%20CQRS-orange)
![License](https://img.shields.io/badge/License-MIT-green)

> **Demo / reference implementation** inspired by enterprise insurance work (agent portal,
> quote flow, payment & notification integration). **This is not company code** — it is a
> clean, self-contained showcase built with mock data and mock integrations.

A full-stack insurance platform slice: an agent prices a **quote**, issues a **policy**, and
pays the premium through a **mock payment gateway** that activates the policy and fires a
**notification**. Built with **Clean Architecture + CQRS/MediatR** on **.NET 8**, a
**PostgreSQL** store via **EF Core**, **JWT + role-based access**, and a small **React** client.

---

## ✨ Features

- **Quote flow** — price a quote with a pure-domain premium calculator (product line × coverage × duration × risk).
- **Policy issuance** — convert an accepted quote into a policy (`PendingPayment` → `Active`).
- **Payment integration (mock)** — simulated gateway with a reference id, latency and a decline path.
- **Notification service (mock)** — logged "outbox" email on successful activation.
- **JWT auth + RBAC** — seeded `Admin` and `Agent` accounts; `Admin`-only endpoints.
- **CQRS + MediatR** — every use-case is a command/query with a dedicated handler.
- **FluentValidation pipeline** — validation runs as a MediatR behaviour, not inside handlers.
- **Global exception handling** — consistent RFC 7807 `ProblemDetails` responses.
- **Swagger UI** with a Bearer auth field, plus a `/health` endpoint.

## 🏛️ Architecture

Clean Architecture: dependencies point **inward**. The Domain knows nothing of EF Core, the
Application depends only on abstractions, and Infrastructure/API sit on the outside.

```mermaid
flowchart TD
    subgraph Presentation["Insurance.Api  ·  Presentation"]
        C[Controllers] --> M[MediatR ISender]
        MW[Global exception middleware]
        JWT[JWT auth + RBAC]
    end
    subgraph Application["Insurance.Application  ·  Use-cases"]
        H[Command / Query handlers]
        V[Validation behaviour]
        P[Ports: IPaymentGateway · INotificationService · IJwtTokenService · IApplicationDbContext]
    end
    subgraph Domain["Insurance.Domain  ·  Enterprise rules"]
        E[Entities + Enums]
        PC[PremiumCalculator]
    end
    subgraph Infrastructure["Insurance.Infrastructure  ·  Implementations"]
        DB[(EF Core + PostgreSQL)]
        PAY[MockPaymentGateway]
        NOTE[MockNotificationService]
        TOK[JwtTokenService · BCrypt]
    end

    M --> H
    H --> P
    H --> E
    H --> PC
    P -. implemented by .-> DB
    P -. implemented by .-> PAY
    P -. implemented by .-> NOTE
    P -. implemented by .-> TOK
    Client[React client] --> C
```

**Premium payment flow:**

```mermaid
sequenceDiagram
    participant A as Agent (React)
    participant API as Web API
    participant DB as PostgreSQL
    participant PG as Mock Gateway
    participant N as Notification Outbox
    A->>API: POST /api/quotes
    API->>DB: persist Quote (premium calculated)
    A->>API: POST /api/policies { quoteId }
    API->>DB: persist Policy (PendingPayment)
    A->>API: POST /api/policies/{id}/payments
    API->>PG: charge(premium)
    PG-->>API: approved (reference)
    API->>DB: Policy -> Active, Payment -> Succeeded
    API->>N: send activation notice
    API-->>A: PaymentDto
```

## 🧱 Project structure

```
dotnet-insurance-platform-demo/
├── src/
│   ├── Insurance.Domain/          # entities, enums, PremiumCalculator (no dependencies)
│   ├── Insurance.Application/     # CQRS commands/queries, MediatR handlers, validators, ports
│   ├── Insurance.Infrastructure/  # EF Core + PostgreSQL, JWT, BCrypt, mock gateway & notifications
│   └── Insurance.Api/             # controllers, JWT setup, Swagger, global exception middleware
├── client/                        # React + Vite + TS client (quote → issue → pay)
├── tests/Insurance.Application.Tests/  # xUnit: domain pricing + handler tests
├── docker-compose.yml             # postgres + api + client
├── requests.http                  # ready-to-run sample requests
└── InsurancePlatform.sln
```

## 🚀 Run it locally

**Prerequisites:** [Docker Desktop](https://www.docker.com/products/docker-desktop/). (No local .NET/Node SDK required.)

```bash
docker compose up --build
```

| Service        | URL                                              |
|----------------|--------------------------------------------------|
| API + Swagger  | http://localhost:8080/swagger                    |
| Health check   | http://localhost:8080/health                     |
| React client   | http://localhost:8081                            |
| PostgreSQL     | localhost:5432 (`postgres` / `postgres`)         |

The API creates its schema on startup (`EnsureCreated`) and seeds agents, customers and the
demo accounts below. It retries while PostgreSQL warms up, so first boot may take a few seconds.

### Seeded accounts

| Role  | Email              | Password   |
|-------|--------------------|------------|
| Admin | `admin@demo.local` | `Admin@123` |
| Agent | `agent@demo.local` | `Agent@123` |

### Try the flow from the client

Open http://localhost:8081, sign in, pick a customer, **Get quote → Issue policy → Pay premium**,
and watch the policy flip to `Active`. The notification "email" appears in the API container logs:

```bash
docker compose logs -f api    # look for "[Notification Outbox]"
```

### Or via the API directly

See [`requests.http`](./requests.http), or in Swagger: `POST /api/auth/login` →
**Authorize** with the returned token → exercise quotes / policies / payments.

## 🔐 Auth & roles

JWTs carry the user's `role`. `[Authorize]` protects all business endpoints; `GET /api/agents`
is `Admin`-only (`[Authorize(Roles = "Admin")]`) to demonstrate role-based access.

## 🧪 Tests

```bash
dotnet test          # requires the .NET 8 SDK locally
```

- `PremiumCalculatorTests` — pure domain pricing rules.
- `CreateQuoteCommandHandlerTests` — handler behaviour against EF Core InMemory.

## 📝 Notes

- **Everything external is mocked.** The payment gateway and notifications never call a real
  service; the gateway declines implausibly large amounts to exercise the failure path.
- **`EnsureCreated`** is used for a friction-free demo. A production system would use EF Core
  **migrations** (`dotnet ef migrations add` / `Database.Migrate()`).
- Secrets (JWT key, DB password) are demo placeholders — replace them via environment variables.

## 📄 License

[MIT](./LICENSE) © 2026 Sira Sirapavarad
