# Visão Arquitetural — InvestFlow

## Modelo C4 — System Context

```
                    ┌─────────────────┐
                    │   Cliente       │
                    │  (Investidor)   │
                    └────────┬────────┘
                             │ HTTP/REST
                             │ JWT Auth
                    ┌────────▼────────┐
                    │                 │
                    │   InvestFlow    │◄────── Arquivo COTAHIST (B3)
                    │   (Sistema)     │        TXT posicional
                    │                 │
                    └────────┬────────┘
                             │ Kafka
                             │ (IR dedo-duro)
                    ┌────────▼────────┐
                    │  Receita Federal│
                    │   (Downstream)  │
                    └─────────────────┘
```

**Atores**:
- **Cliente**: Investidor pessoa física que adere ao produto de compra programada
- **Administrador**: Equipe de Research que define a cesta Top Five
- **B3**: Fonte de cotações via arquivo COTAHIST
- **Receita Federal**: Consumidor de eventos de IR via Kafka

---

## Modelo C4 — Container

```
┌──────────────────────────────────────────────────────────────┐
│                        InvestFlow                            │
│                                                              │
│  ┌──────────────┐      ┌──────────────┐                    │
│  │  API REST    │◄────►│   MediatR    │                    │
│  │ (ASP.NET     │      │   Pipeline   │                    │
│  │  Minimal)    │      └──────┬───────┘                    │
│  └──────────────┘             │                            │
│                        ┌──────▼───────┐                    │
│                         │   Módulos   │                    │
│                         │             │                    │
│                         │ • Clientes  │                    │
│                         │ • Cestas    │                    │
│                         │ • Compras   │                    │
│                         │ • Distribuição                   │
│                         │ • Rebalance │                    │
│                         │ • Custódia  │                    │
│                         │ • IR        │                    │
│                        └──────┬───────┘                    │
│                         ┌─────▼──────┐                     │
│                         │  EF Core   │                     │
│                         │  DbContext │                     │
│                        └─────┬───────┘                     │
└───────────────────────────────┼────────────────────────────┘
                                │
                    ┌───────────▼───────────┐
                    │      MySQL 8          │
                    └───────────────────────┘

                    ┌───────────────────────┐
                    │   Apache Kafka        │
                    │  (ir-dedo-duro)       │
                    └───────────────────────┘

                    ┌───────────────────────┐
                    │   Quartz.NET          │
                    │  (Scheduler Jobs)     │
                    └───────────────────────┘
```

---

## Princípios Arquiteturais

| Princípio | Aplicação |
|---|---|
| **Separation of Concerns** | Módulos independentes por domínio; Clean Arch dentro de cada módulo |
| **Dependency Inversion** | Application depende de abstrações; Infrastructure implementa |
| **Single Responsibility** | Cada handler MediatR tem uma única responsabilidade |
| **DRY** | Shared kernel em InvestFlow.Shared (ValueObjects, abstrações) |

---

## Fluxo de Dados — Motor de Compra

```
1. Quartz Job dispara (dia 5/15/25 às 06:00)
   ↓
2. ExecutarCompraProgramadaCommand enviado via MediatR
   ↓
3. Pipeline Behaviors:
   - LoggingBehavior
   - ValidationBehavior
   - TransactionBehavior
   ↓
4. Handler executa:
   - Busca clientes ativos
   - Busca cotação (CotahistParser)
   - Calcula distribuição
   - Persiste OrdemCompra + atualiza Custódia
   - Commit transação
   ↓
5. Domain Event: CompraExecutadaEvent
   ↓
6. Event Handler: PublicarIrDedoDuroEventHandler
   - Calcula IR 0,005%
   - Publica no Kafka
```

---

## Decisões Arquiteturais

- [ADR-001](../adrs/ADR-001-monolito-modular.md) — Monolito Modular
- [ADR-002](../adrs/ADR-002-mediatr-cqrs.md) — MediatR + CQRS
- [ADR-003](../adrs/ADR-003-mysql-ef-core.md) — MySQL + EF Core
- [ADR-004](../adrs/ADR-004-kafka-ir.md) — Kafka para IR
- [ADR-005](../adrs/ADR-005-quartz-scheduler.md) — Quartz.NET
- [ADR-006](../adrs/ADR-006-cotahist-parser.md) — Parser COTAHIST
- [ADR-007](../adrs/ADR-007-clean-architecture.md) — Clean Architecture
