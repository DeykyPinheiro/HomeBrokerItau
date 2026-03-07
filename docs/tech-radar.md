# Tech Radar — InvestFlow

Inspirado no modelo ThoughtWorks Technology Radar.  
Atualizado em: 2026-02-28

---

## Adopt — Use com confiança, padrão do projeto

| Tecnologia | Categoria | Justificativa |
|---|---|---|
| .NET 8 LTS | Plataforma | Runtime estável, suporte até Nov/2026, performance líder em benchmarks |
| C# 12 | Linguagem | Primary constructors, collection expressions, melhoram legibilidade |
| ASP.NET Core Minimal APIs | Web | Leve, sem overhead de Controllers, ideal para CQRS com MediatR |
| MediatR 12 | Padrão | Desacoplamento de módulos sem referência direta — pilar do monolito modular |
| Entity Framework Core 8 | ORM | Migrações versionadas, integração nativa com .NET DI, suporte MySQL via Pomelo |
| xUnit + FluentAssertions | Testes | Padrão de mercado .NET, assertions expressivas, sem boilerplate |
| Serilog | Logging | Logs estruturados JSON, sinks flexíveis, integração nativa ASP.NET Core |
| Docker + docker-compose | Infra local | Reprodutibilidade de ambiente sem instalação manual |
| Conventional Commits | Processo | Histórico de git legível, base para CHANGELOG automático futuro |
| Quartz.NET | Scheduler | Maduro, suporta cron expressions, persistência de jobs no banco |
| FluentValidation | Validação | Regras expressivas, integração com MediatR pipeline behaviors |

---

## Trial — Promissor, usando com cautela

| Tecnologia | Categoria | Justificativa |
|---|---|---|
| OpenTelemetry SDK | Observabilidade | Padrão emergente, ainda em maturação no ecossistema .NET — avaliar em produção |
| TestContainers .NET | Testes integração | Excelente DX, mas adiciona tempo de CI — avaliar threshold aceitável |
| prometheus-net | Métricas | Funciona bem, mas Grafana dashboard requer configuração extra |
| Confluent.Kafka | Mensageria | Biblioteca oficial, mas Kafka local via Docker pode ser instável — monitorar |

---

## Assess — Avaliar para fases futuras

| Tecnologia | Categoria | Justificativa |
|---|---|---|
| MassTransit | Mensageria | Abstração sobre Kafka/RabbitMQ — útil se precisar de Saga Pattern no rebalanceamento |
| NetArchTest | Arch Fitness | Testes que garantem Clean Arch não seja violada — ideal para Fase 4 |
| Carter | Web | Alternative a Minimal APIs para organizar endpoints — avaliar se Minimal APIs ficar complexa |
| Vertical Slice Architecture | Padrão | Alternativa ao Clean Arch modular — não adotar agora, mas vale entender |
| Seq | Logging | UI para Serilog logs — útil em dev, dispensável em prod com ELK/Grafana Loki |

---

## Hold — Evitar neste projeto

| Tecnologia | Categoria | Motivo |
|---|---|---|
| Repositório Genérico (`IRepository<T>`) | Padrão | Anti-pattern com EF Core — DbContext já é unit of work; adiciona camada sem valor |
| AutoMapper | Mapeamento | Magia implícita dificulta debugging; prefira mapeamento manual ou Mapster explícito |
| Dapper (junto com EF Core) | ORM | Misturar dois ORMs aumenta complexidade sem ganho real neste cenário |
| float / double para valores monetários | Linguagem | Erro de arredondamento em cálculos financeiros — sempre usar `decimal` |
| `.Result` / `.Wait()` em código async | C# | Deadlocks em ASP.NET Core — nunca bloquear thread de IO |
| Migrations manuais (SQL direto) | Banco | Perda de versionamento e rastreabilidade — sempre via `dotnet ef migrations add` |
