# ADR-005 — Quartz.NET como scheduler de compras programadas

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O motor de compra deve executar nos **dias 5, 15 e 25 de cada mês** (ou no próximo dia útil, se cair em fim de semana). Precisamos de um mecanismo confiável de agendamento.

Opções avaliadas:
1. **Hosted Service + Timer** — loop com `Task.Delay`, verificação manual de data
2. **Quartz.NET** — scheduler maduro com suporte a cron, persistência, clustering
3. **Hangfire** — scheduler com dashboard UI, foco em background jobs
4. **CRON via SO / crontab** — agendamento externo ao processo

## Decisão

Usar **Quartz.NET 3.13+** integrado ao ASP.NET Core via `Quartz.AspNetCore`.

## Justificativa

| Critério | Hosted Service | **Quartz.NET** | Hangfire |
|---|---|---|---|
| Suporte a cron expression | Não (manual) | Sim | Sim |
| Persistência de jobs no banco | Não | Sim (MySQL) | Sim (MySQL) |
| Idempotência por data | Manual | Via JobKey | Via job unique |
| Misfire handling | Manual | Nativo | Nativo |
| Overhead | Zero | Baixo | Médio (UI + tabelas extras) |
| Adequado ao projeto | Frágil | Perfeito | Mais pesado que necessário |

**Misfire handling**: Se o servidor estiver fora no dia 5 e voltar no dia 6, o Quartz executa o job em atraso (política `FireAndProceed`).

## Configuração de Jobs

```csharp
trigger = TriggerBuilder.Create()
    .WithIdentity("compra-programada-trigger")
    .WithCronSchedule("0 0 6 5,15,25 * ?",
        x => x.InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"))
              .WithMisfireHandlingInstructionFireAndProceed())
    .Build();
```

**Ajuste de dia útil**: Implementado dentro do job — se hoje é sábado/domingo, não executa (o cron já dispara segunda-feira via lógica de ajuste no handler).

## Idempotência

Tabela `compras_execucoes` com constraint UNIQUE em `(data_execucao, tipo_execucao)` garante que o motor nunca processa a mesma data duas vezes, mesmo se o job for disparado manualmente.

## Consequências

**Positivas**:
- Cron expression legível e testável
- Persistência no MySQL — jobs sobrevivem a reinicializações
- Trigger manual via endpoint admin para demonstração e testes

**Negativas**:
- Adiciona tabelas Quartz ao schema (`QRTZ_*`) — isoladas do schema de negócio
- Dependência extra — mitigada por maturidade da lib (desde 2007 no ecossistema Java/Quartz)

## Referências

- Quartz.NET: https://www.quartz-scheduler.net
- [docs/tech-stack.md](../tech-stack.md)
- [ADR-001](ADR-001-monolito-modular.md)
