# ADR-001 — Monolito Modular como Arquitetura Base

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O projeto InvestFlow é um sistema de compra programada de ações para a Itaú Corretora. Precisa suportar múltiplos domínios interconectados: clientes, cestas de recomendação, motor de compra, distribuição de ativos, rebalanceamento, custódia e IR.

As opções avaliadas foram:

1. **Monolito simples** — tudo em um único projeto sem separação modular
2. **Monolito modular** — projetos/namespaces separados por domínio, comunicação via MediatR
3. **Microsserviços** — serviços independentes com comunicação via HTTP/Kafka

## Decisão

Adotar **Monolito Modular** com Clean Architecture.

## Justificativa

| Critério | Monolito simples | **Monolito Modular** | Microsserviços |
|---|---|---|---|
| Complexidade de setup | Baixa | Média | Alta |
| Isolamento de domínios | Nenhum | Alto | Máximo |
| Deploy | Simples | Simples | Complexo |
| Testabilidade | Baixa | Alta | Alta (com overhead) |
| Adequado para desafio técnico | Sim | Sim (melhor) | Não (over-engineering) |
| Escalabilidade futura | Baixa | Média (split possível) | Alta |

O monolito modular permite:
- Módulos com fronteiras bem definidas (Clientes, Compras, IR, etc.)
- Comunicação via MediatR sem acoplamento direto entre módulos
- Deploy simples (um único processo)
- Facilidade de demonstração e execução
- Migração futura para microsserviços extração módulo a módulo se necessário

## Consequências

**Positivas**:
- Setup simples: `docker-compose up` + `dotnet run`
- Transações distribuídas não são necessárias (tudo no mesmo processo + banco)
- Fácil de testar (TestContainers com um único banco)
- Demonstrável em vídeo sem infraestrutura complexa

**Negativas**:
- Escala horizontalmente como unidade (não por módulo)
- Risco de violação de fronteiras se não houver disciplina — mitigado por Architecture Fitness Functions (Fase 4)

## Alternativas Rejeitadas

**Microsserviços**: Over-engineering para o contexto de um desafio técnico. Adicionaria complexidade de service discovery, distributed tracing, transações distribuídas (Saga), sem benefício real no escopo atual.

## Referências

- [docs/tech-stack.md](../tech-stack.md)
- [docs/architecture/overview.md](../architecture/overview.md)
