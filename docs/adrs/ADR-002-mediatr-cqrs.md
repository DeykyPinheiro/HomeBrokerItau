# ADR-002 — MediatR + CQRS como padrão de comunicação interna

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O sistema possui múltiplos módulos (Clientes, Compras, Rebalanceamento, IR, etc.) que precisam se comunicar sem acoplamento direto. Precisamos de uma forma de separar leitura (Queries) de escrita (Commands) e de propagar eventos de domínio entre módulos.

Opções avaliadas:
1. Chamada direta entre serviços (`IClienteService.Executar()`)
2. MediatR com CQRS (Commands + Queries + Notifications)
3. Eventos via Kafka interno (overkill para comunicação in-process)

## Decisão

Usar **MediatR 12** como mediador para toda comunicação interna, com separação explícita de **Commands** (escrita) e **Queries** (leitura).

## Justificativa

- Desacopla módulos: nenhum módulo referencia diretamente outro
- Pipeline behaviors: validação (FluentValidation), logging, transaction management aplicados automaticamente a todos os handlers
- Notifications: eventos de domínio propagados sem o emissor conhecer os receptores
- Testabilidade: handlers testáveis de forma isolada com Moq do `IMediator`
- Padrão amplamente adotado no ecossistema .NET — equipe não precisa aprender abstrações customizadas

## Estrutura

```
Commands/
  ExecutarAdesaoCommand.cs
  ExecutarAdesaoCommandHandler.cs
  ExecutarAdesaoCommandValidator.cs   ← FluentValidation
Queries/
  ConsultarCarteiraQuery.cs
  ConsultarCarteiraQueryHandler.cs
Notifications/ (eventos de domínio)
  ClienteAderiuEvent.cs
  ClienteAderiuEventHandler.cs        ← outro módulo pode ouvir
```

## Pipeline Behaviors (ordem de execução)

```
Request
  → LoggingBehavior (log de início/fim + correlationId)
  → ValidationBehavior (FluentValidation — rejeita antes do handler)
  → TransactionBehavior (apenas Commands — abre transação EF Core)
  → Handler
```

## Consequências

**Positivas**:
- Módulos verdadeiramente independentes — violação de fronteira causa erro de compilação
- Logging e validação automáticos via pipeline — não duplicados em cada handler
- Fácil adicionar cross-cutting concerns (ex: cache em Queries, audit log)

**Negativas**:
- Debugging mais indireto (requisição passa por pipeline antes de chegar no handler)
- Overhead mínimo de reflection — irrelevante no contexto de volume esperado

## Referências

- [docs/tech-stack.md](../tech-stack.md)
- MediatR docs: https://github.com/jbogard/MediatR
