# Cash Flow Microservices

[Leia em português](README.pt-BR.md)

Software architecture challenge: microservices for financial entries and daily cash flow consolidation, built with C#, .NET 9, RabbitMQ, PostgreSQL, and MongoDB.

## Highlights

- **Asynchronous communication** with RabbitMQ and the Transactional Outbox pattern
- **Failure isolation**: entries can still be created, updated, and deleted while the consolidation service is down
- **Idempotent creation** and event versioning, so older events do not overwrite newer data
- **JWT authentication and role-based authorization** with Keycloak
- **Observability** with OpenTelemetry, Jaeger, Prometheus, Grafana, and Loki
- **Unit tests** and a k6 load test

## Architecture

![C4 diagram of the solution](docs/c4.drawio.png)

```text
Entries API -> PostgreSQL -> Transactional Outbox -> RabbitMQ -> Consumer -> MongoDB -> Daily Consolidation API
```

| Component | Responsibility | Storage |
| --- | --- | --- |
| `MicroService.ControleLancamentos` | Manages financial entries | PostgreSQL |
| `Consumer.ConsolidadoDiario` | Consumes events and maintains the entries projection | MongoDB |
| `MicroService.ConsolidadoDiario` | Generates and returns the daily consolidation | MongoDB |

The Micro Frontend and BFF shown in the diagram belong to the target architecture. The current implementation covers the backend services and infrastructure.

## Getting Started

Requirements: .NET 9 SDK and Docker. Run all commands from the repository root.

```powershell
docker compose -f src/docker-compose.yml -f src/docker-compose.observability.yml up --build -d
```

| Service | URL |
| --- | --- |
| Entries API | http://localhost:5001 |
| Daily Consolidation API | http://localhost:5002 |
| Keycloak | http://localhost:8080 |
| RabbitMQ Management | http://localhost:15672 |
| Grafana | http://localhost:3000 |
| Prometheus | http://localhost:9090 |
| Jaeger | http://localhost:16686 |

The Keycloak realm, clients, roles, and test user are imported automatically. These settings are for local use only.

## API

| Service | Method | Endpoint |
| --- | --- | --- |
| Entries | POST | `/lancamentos` (requires the `Idempotency-Key` header) |
| Entries | GET | `/lancamentos` and `/lancamentos/{id}` |
| Entries | PUT | `/lancamentos/{id}` |
| Entries | DELETE | `/lancamentos/{id}` |
| Consolidation | GET | `/consolidado-diario/{date}` |
| Consolidation | POST | `/consolidado-diario/{date}/gerar` |

Both services expose `/health` and `/openapi/v1.json`. Postman collections are available in [src/postman](src/postman).

## Tests

```powershell
dotnet test src/DesafioArquitetura.sln
k6 run -e K6_TOKEN=YOUR_TOKEN src/tests/LoadTest/consolidado-50rps.js
```

Reference load test result recorded during development: 50 requests per second for 60 seconds, 0% HTTP failures, and P95 of about 6.54 ms. The solution does not have automated integration tests yet.

## Documentation

Requirements, target architecture, security, observability, costs, and next steps are in [docs](docs), and the architecture decisions are in [docs/adr](docs/adr) (in Portuguese).
