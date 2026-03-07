# Tech Stack — InvestFlow

## Linguagem e Runtime

| Componente | Tecnologia | Versão | Justificativa |
|---|---|---|---|
| Runtime | .NET | 8.0 LTS | Obrigatório pelo desafio. LTS até Nov/2026 |
| Linguagem | C# | 12 | Recursos modernos: primary constructors, collection expressions |

---

## Backend

| Componente | Biblioteca | Versão | Uso no sistema | ADR |
|---|---|---|---|---|
| Web Framework | ASP.NET Core Minimal APIs | 8.0 | Entry point HTTP, roteamento, middleware | — |
| CQRS / Mediador | MediatR | 12.4+ | Comunicação interna entre módulos sem acoplamento direto | [ADR-002](adrs/ADR-002-mediatr-cqrs.md) |
| Validação | FluentValidation | 11.x | Validação de commands/requests com regras expressivas | — |
| ORM | Entity Framework Core | 8.0 | Mapeamento objeto-relacional, migrações versionadas | [ADR-003](adrs/ADR-003-mysql-ef-core.md) |
| Driver MySQL | Pomelo.EntityFrameworkCore.MySql | 8.0 | Conector EF Core para MySQL 8 | [ADR-003](adrs/ADR-003-mysql-ef-core.md) |
| Mensageria | Confluent.Kafka | 2.5+ | Producer assíncrono para tópico IR dedo-duro | [ADR-004](adrs/ADR-004-kafka-ir.md) |
| Scheduler | Quartz.NET | 3.13+ | Jobs nos dias 5/15/25 com ajuste de dia útil | [ADR-005](adrs/ADR-005-quartz-scheduler.md) |
| Documentação API | Swashbuckle.AspNetCore | 6.6+ | Swagger UI + OpenAPI spec | — |
| Logging | Serilog | 3.x | Logs estruturados (JSON) com sinks Console + File | — |
| Observabilidade | OpenTelemetry SDK | 1.8+ | Tracing distribuído | — |
| Métricas | prometheus-net.AspNetCore | 8.x | Exposição de métricas `/metrics` para Prometheus | — |

---

## Banco de Dados

| Componente | Tecnologia | Versão | Uso |
|---|---|---|---|
| Banco relacional | MySQL | 8.0 | Persistência principal de clientes, ordens, custódia, IR |
| Migrações | EF Core Migrations | 8.0 | Versionamento do schema — `dotnet ef migrations add` |

Estratégia: schema único (`investflow`), tabelas prefixadas por módulo (`clientes_`, `cestas_`, `compras_`, `custodia_`, `ir_`).

---

## Infraestrutura (Docker)

| Serviço | Imagem | Porta | Uso |
|---|---|---|---|
| MySQL | mysql:8.0 | 3306 | Banco principal |
| Zookeeper | confluentinc/cp-zookeeper:7.6 | 2181 | Coordenação do Kafka |
| Kafka | confluentinc/cp-kafka:7.6 | 9092 | Tópico `ir-dedo-duro` |
| Prometheus | prom/prometheus:latest | 9090 | Coleta de métricas (opcional local) |
| Kafka UI | provectuslabs/kafka-ui | 8080 | Visualização de tópicos (dev) |

---

## Testes

| Biblioteca | Versão | Uso |
|---|---|---|
| xUnit | 2.7+ | Framework de testes principal |
| FluentAssertions | 6.x | Assertions expressivas e legíveis |
| TestContainers | 3.x | Containers reais para testes de integração (MySQL + Kafka) |
| Moq | 4.x | Mocks de dependências em testes unitários |
| coverlet | 6.x | Geração de relatório de cobertura de código |

Execução:
```bash
dotnet test --collect:"XPlat Code Coverage"
```

Cobertura mínima: **70%** (unitários + integração).

---

## Ferramentas de Desenvolvimento

| Ferramenta | Versão | Uso |
|---|---|---|
| dotnet-ef | 8.0 | CLI para migrações EF Core |
| Rider / VS 2022 | — | IDEs recomendadas |
| Docker Desktop | 4.x+ | Infraestrutura local |
| Postman / Bruno | — | Testes manuais de API |
| dotnet-outdated | — | Verificar dependências desatualizadas |

---

## Padrões Arquiteturais

| Padrão | Onde se aplica |
|---|---|
| Clean Architecture | Separação Domain / Application / Infrastructure / API |
| Monolito Modular | Módulos independentes dentro de um único processo |
| CQRS | Commands (escrita) e Queries (leitura) separados via MediatR |
| Domain Events | Publicados internamente via MediatR notifications |
| Outbox Pattern | (futuro) Garantia de publicação no Kafka sem 2-phase commit |

---

## Parser COTAHIST

Implementação própria (sem biblioteca de terceiros) — leitura posicional de arquivo TXT com campos de tamanho fixo (245 chars/linha), conforme layout oficial B3.

Referência: [diretrizes_teste_itau_v2/layout-cotahist-b3.md](../diretrizes_teste_itau_v2/layout-cotahist-b3.md)  
ADR: [ADR-006](adrs/ADR-006-cotahist-parser.md)

---

## Dependências de Terceiros — Resumo NuGet

```xml
<PackageReference Include="MediatR" Version="12.4.*" />
<PackageReference Include="FluentValidation.AspNetCore" Version="11.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.*" />
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.*" />
<PackageReference Include="Confluent.Kafka" Version="2.5.*" />
<PackageReference Include="Quartz.AspNetCore" Version="3.13.*" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.*" />
<PackageReference Include="Serilog.AspNetCore" Version="8.*" />
<PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.8.*" />
<PackageReference Include="prometheus-net.AspNetCore" Version="8.*" />
<!-- Testes -->
<PackageReference Include="xunit" Version="2.7.*" />
<PackageReference Include="FluentAssertions" Version="6.*" />
<PackageReference Include="Testcontainers.MySql" Version="3.*" />
<PackageReference Include="Testcontainers.Kafka" Version="3.*" />
<PackageReference Include="Moq" Version="4.*" />
```
