# ADR-007 — Clean Architecture como organização interna dos módulos

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

Dentro de cada módulo do monolito modular, precisamos de uma organização que separe responsabilidades, facilite testes e evite que regras de negócio dependam de detalhes de infraestrutura (banco, Kafka, HTTP).

Opções avaliadas:
1. **Sem separação** — tudo junto em uma pasta
2. **Clean Architecture** — Domain / Application / Infrastructure
3. **Vertical Slice** — uma pasta por feature completa (Domain + Application + Infra juntos)

## Decisão

Adotar **Clean Architecture** dentro de cada módulo com as camadas:

```
Domain         ← Entidades, ValueObjects, Enums, regras de negócio puras
Application    ← Commands, Queries, Handlers (MediatR), Validators, Interfaces
Infrastructure ← EF Core, Kafka, leitura de arquivo (COTAHIST), implementações concretas
```

## Regras de Dependência

```
Domain         ← não depende de nada externo
Application    ← depende de Domain; depende de abstrações (interfaces) de Infrastructure
Infrastructure ← depende de Application; implementa as interfaces
API            ← depende de Application (Commands/Queries); não acessa Infrastructure diretamente
```

Verificação automática via Architecture Fitness Functions (Fase 4) com NetArchTest.

## Justificativa

- **Testabilidade**: Domain e Application testáveis sem banco ou Kafka (usando Moq)
- **Isolamento**: mudança de ORM (ex: EF Core → Dapper) não afeta Domain nem Application
- **Legibilidade**: estrutura previsível — qualquer dev sabe onde encontrar cada coisa
- **DDD-ready**: Domain com entidades ricas (não anêmicas) — comportamento no objeto, não em services
- Padrão reconhecido no mercado — avaliadores do desafio familiarizados

## O que NÃO aplicar (pragmatismo)

- Sem `IRepository<T>` genérico — DbContext é suficiente
- Sem camada de Application Services separada de Handlers — o handler MediatR é o application service
- Sem mapeamento de Domain entities para DTOs em toda operação — apenas quando necessário (saída da API)
- Domain Events via MediatR Notifications — sem framework adicional de eventos

## Exemplo de Estrutura Real

```
InvestFlow.Modules/
└── Clientes/
    ├── Domain/
    │   ├── Entities/
    │   │   └── Cliente.cs          ← entidade com comportamento
    │   ├── ValueObjects/
    │   │   ├── Cpf.cs
    │   │   └── ValorMensal.cs
    │   └── Events/
    │       └── ClienteAderiuEvent.cs
    ├── Application/
    │   ├── Commands/
    │   │   └── ExecutarAdesao/
    │   │       ├── ExecutarAdesaoCommand.cs
    │   │       ├── ExecutarAdesaoCommandHandler.cs
    │   │       └── ExecutarAdesaoCommandValidator.cs
    │   ├── Queries/
    │   │   └── ConsultarCarteira/
    │   │       ├── ConsultarCarteiraQuery.cs
    │   │       └── ConsultarCarteiraQueryHandler.cs
    │   └── Interfaces/
    │       └── IClienteRepository.cs   ← abstração (implementada na Infra)
    └── Infrastructure/
        ├── Persistence/
        │   ├── ClienteConfiguration.cs  ← Fluent API EF Core
        │   └── ClienteRepository.cs
        └── ClientesModuleRegistration.cs ← DI registration
```

## Consequências

**Positivas**:
- Handlers testáveis sem banco — mock de `IClienteRepository`
- Domain sem dependências — puro C#, rápido de testar
- Estrutura que facilita eventual extração de módulo para microsserviço

**Negativas**:
- Mais arquivos que abordagem flat — mitigado pela previsibilidade da estrutura

## Referências

- Clean Architecture (Robert C. Martin)
- [ADR-001](ADR-001-monolito-modular.md)
- [ADR-002](ADR-002-mediatr-cqrs.md)
- [docs/architecture/modules.md](../architecture/modules.md)
