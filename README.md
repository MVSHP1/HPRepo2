# Order Summary Service (HPRepo2)

Implements the Order Summary bounded context for the eCommerce platform.

## Purpose
Provides a fast, query-optimized projection of order headers and aggregated line totals for UI dashboards, account pages, and reporting APIs.

## High-Level Features (Planned)
- Get single order summary by OrderId.
- List recent summaries for a customer (pagination).
- Event-driven projection updates (e.g., OrderCreated, OrderLineAdded, OrderShipped).
- Optional caching layer (Redis) for hot summaries.
- Observability (OpenTelemetry metrics/tracing) (future).
- Secure endpoints (JWT scopes) (future).

## Tech Stack
- .NET 8 (ASP.NET Core Minimal API)
- (Future) EF Core / Dapper for read models
- (Future) Message broker for event consumption
- Serilog for logging
- GitHub Actions CI

## Quick Start
```bash
dotnet restore
dotnet build
dotnet run --project src/OrderSummary.Api
```
Visit: http://localhost:5000/swagger (or the actual bound port)

## Docker
```bash
docker build -t ordersummary:dev .
docker run -p 8080:8080 ordersummary:dev
```

## Solution Structure
```text
src/
  OrderSummary.Api            # API host (Minimal API)
  OrderSummary.Application    # Application layer (commands/queries/validators)
  OrderSummary.Domain         # Domain entities & logic
  OrderSummary.Infrastructure # Persistence, external integrations
tests/
  OrderSummary.UnitTests
  OrderSummary.IntegrationTests
```

## Domain Model (Initial)
```mermaid
classDiagram
class OrderSummary {
  +Guid OrderId
  +int LineCount
  +decimal Total
  +string Currency
  +DateTime LastUpdatedUtc
}
```

## Roadmap
- [ ] Introduce MediatR for queries
- [ ] Implement persistence (choose DB)
- [ ] Add projection update handler for order events
- [ ] Add caching layer
- [ ] OpenTelemetry tracing & metrics
- [ ] JWT auth & scope enforcement
- [ ] Resilience policies (Polly)
- [ ] Performance tests

## Contributing
1. Create a feature branch
2. Add tests
3. Open PR with clear description and any ADR updates
4. Ensure CI passes

## License
(Choose an appropriate license – MIT, Apache-2.0, etc.)