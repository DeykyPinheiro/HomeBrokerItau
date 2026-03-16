# Dependency Diagrams — HomeBrokerItau

> **Refactor status**: Clientes module pilot completed. Run `dotnet build` and `dotnet test` from `src/HomeBrokerItau` to validate.

## 1. Current Architecture — Dependency Graph

```
                                    ┌─────────────────────────────────┐
                                    │      HomeBrokerItau (Host)       │
                                    │  - Program.cs                    │
                                    │  - HomeBrokerDbContext           │
                                    │  - Migrations                    │
                                    │  - Extensions (Swagger, Health)  │
                                    └───────────────┬─────────────────┘
                                                    │
        ┌───────────────────────────────────────────┼───────────────────────────────────────────┐
        │                                           │                                           │
        ▼                                           ▼                                           ▼
┌───────────────┐     ┌─────────────────────────────────────────────────────────────────────────────┐
│ HomeBrokerItau│     │                         MODULES (flat)                                      │
│   .Shared     │◄────┤                                                                             │
└───────┬───────┘     │  Clientes  Cestas  Compras  Cotacoes  Custodia  Distribuicao  Rebalanceamento  IR │
        │             │     │        │       │         │         │            │              │       │   │
        │             │     └────────┴───────┴─────────┴─────────┴────────────┴──────────────┴───────┘   │
        │             │                                                                                   │
        │             │  Cross-module references (VIOLATIONS):                                            │
        │             │  • Compras ───────► Clientes, Cestas, Cotacoes, Custodia                          │
        │             │  • Rebalanceamento ► Clientes, Cestas, Compras, Cotacoes, Custodia                │
        │             └──────────────────────────────────────────────────────────────────────────────────┘
        │
        └──► All modules reference HomeBrokerItau.Shared
```

### Current Module Internal Structure (Clientes example)

```
HomeBrokerItau.Modules.Clientes (single project)
├── API/Controllers/ClientesController.cs
├── Application/
│   ├── Commands/ (Adesao, AlteracaoValor, Cancelamento)
│   ├── Queries/ (ListarClientes, ObterClientePorCpf, ObterClientePorId)
│   ├── DTOs/, Interfaces/, Validators/
├── Domain/Entities/
├── Infrastructure/Persistence/
│   ├── ClientesDbContext
│   ├── Repositories/, Configurations/
└── ClientesRegistration.cs
```

---

## 2. Target Architecture — Dependency Graph (Pilot: Clientes only)

```
                                    ┌─────────────────────────────────┐
                                    │      Host (HomeBrokerItau)       │
                                    │  - Program.cs                    │
                                    │  - HomeBrokerDbContext (kept)    │
                                    │  - Extensions                    │
                                    └───────────────┬─────────────────┘
                                                    │
        ┌───────────────────────────────────────────┼───────────────────────────────────────────┐
        │                                           │                                           │
        ▼                                           ▼                                           ▼
┌───────────────────────┐               ┌──────────────────────────┐               ┌─────────────────────────┐
│   BuildingBlocks      │               │  Clientes Module          │               │  Other Modules          │
│  .Domain              │               │  (refactored)             │               │  (unchanged)            │
│  .Application         │◄──────────────│                           │               │  Cestas, Compras, ...   │
│  .Infrastructure      │               │  Clientes.Api             │               │                         │
└───────────────────────┘               │     └──► Clientes.Application            └─────────────────────────┘
        ▲                               │              └──► Clientes.Domain
        │                               │              └──► Clientes.Contracts
        │                               │  Clientes.Infrastructure
        │                               │     └──► Clientes.Application
        │                               │     └──► BuildingBlocks
        │                               │  Clientes.Contracts
        │                               │     └──► BuildingBlocks.Application (MediatR)
        └───────────────────────────────┴──────────────────────────────────────────────
```

### Target Dependency Rules

| Layer              | Allowed Dependencies                    |
|--------------------|-----------------------------------------|
| BuildingBlocks.Domain | (none)                              |
| BuildingBlocks.Application | BuildingBlocks.Domain             |
| BuildingBlocks.Infrastructure | BuildingBlocks.Application, .Domain |
| Clientes.Contracts | BuildingBlocks.Application (IRequest, etc.) |
| Clientes.Domain    | BuildingBlocks.Domain                   |
| Clientes.Application | Clientes.Domain, Clientes.Contracts, BuildingBlocks.Application |
| Clientes.Infrastructure | Clientes.Application, BuildingBlocks.Infrastructure |
| Clientes.Api       | Clientes.Application                    |
| Host               | All module .Api, .Infrastructure, BuildingBlocks |

### Target Module Structure (Clientes — pilot)

```
src/Clientes/
├── Clientes.Contracts      ← DTOs, Commands, Queries (IRequest) for external consumers
├── Clientes.Domain         ← Entities, ValueObjects (if module-specific)
├── Clientes.Application    ← Handlers, Validators, Interfaces
├── Clientes.Infrastructure ← Repositories, Persistence (ClientesDbContext)
└── Clientes.Api            ← Controllers
```

---

## 3. Proposed Full Target (after all modules refactored)

```
                              Host
                               │
        ┌──────────────────────┼──────────────────────┐
        │                      │                      │
        ▼                      ▼                      ▼
  BuildingBlocks         Clientes.*              Orders.*
  (Domain, App, Infra)   (Contracts → Api)       (Contracts → Api)
                               │                      │
                               └──────► Orders.Application may reference Clientes.Contracts only
```
