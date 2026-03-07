# ADR-003 — MySQL 8 + Entity Framework Core como banco de dados

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O desafio técnico exige MySQL como banco de dados. Precisamos escolher a estratégia de acesso a dados: ORM completo, micro-ORM (Dapper), ou acesso direto ADO.NET.

Opções avaliadas:
1. **EF Core 8 + Pomelo** — ORM completo com migrações
2. **Dapper** — micro-ORM, SQL manual
3. **EF Core + Dapper** — ORM para escrita, Dapper para leitura (CQRS)

## Decisão

Usar **Entity Framework Core 8.0** com **Pomelo.EntityFrameworkCore.MySql 8.0** como único mecanismo de acesso a dados.

## Justificativa

- Migrações versionadas via `dotnet ef migrations add` — rastreabilidade total do schema
- Integração nativa com .NET DI e Unit of Work pattern
- Transações gerenciadas automaticamente via `IDbContextTransaction`
- Suporte a MySQL 8 via Pomelo (driver oficial da comunidade, amplamente adotado)
- Cobertura de testes via TestContainers sem necessidade de mocks complexos de repositório
- Volume de dados não justifica otimizações de micro-ORM no MVP

## Convenções de Schema

| Convenção | Exemplo |
|---|---|
| Prefixo por módulo | `clientes_`, `cestas_`, `compras_`, `custodia_`, `ir_` |
| Campos padrão | `id` (BIGINT AUTO_INCREMENT), `created_at`, `updated_at` |
| Soft delete | `deleted_at` nullable (apenas onde necessário) |
| Enums | VARCHAR(50) — nunca INT sem mapeamento explícito |
| Valores monetários | DECIMAL(18,6) — margem para cálculos de preço médio fracionado |

## Decisões de Modelagem

- **Sem Repositório Genérico**: DbContext + DbSet<T> são o repositório. Adicionar `IRepository<T>` seria wrapper sem valor.
- **Sem Lazy Loading**: todas as navegações carregadas via `.Include()` explícito — evita N+1 oculto.
- **Migrations em projeto separado** (ou no Api project): nunca migrations em Domain.

## Consequências

**Positivas**:
- Schema sempre sincronizado com código
- Testes de integração com banco real (TestContainers MySQL)
- LINQ type-safe reduz erros de SQL em tempo de compilação

**Negativas**:
- Queries complexas (ex: rentabilidade com histórico) podem precisar de `.FromSqlRaw()` — aceitável
- EF Core adiciona overhead de change tracking — desabilitar com `.AsNoTracking()` em todas as Queries (leitura)

## Referências

- Pomelo: https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql
- [docs/tech-stack.md](../tech-stack.md)
