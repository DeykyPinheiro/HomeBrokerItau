# Métricas do Produto — InvestFlow

## North Star Metric

**Volume total investido via compras programadas (R$)**

Captura o valor gerado para os clientes e a saúde do produto de forma unificada.

---

## Métricas de Negócio

| Métrica | Definição | Meta MVP |
|---|---|---|
| Clientes ativos | Clientes com status Ativo | > 0 (demo funcional) |
| Aporte médio mensal | Soma aportes / total clientes | — |
| Taxa de execução bem-sucedida | Execuções sem erro / total execuções | ≥ 99% |
| Taxa de distribuição completa | Clientes que receberam ativos / clientes ativos | 100% |
| Cobertura de IR reportado | Eventos IR publicados / operações realizadas | 100% |

---

## Métricas de Qualidade Técnica

| Métrica | Ferramenta | Meta |
|---|---|---|
| Cobertura de testes | dotnet-coverage | ≥ 80% |
| Latência P99 do motor de compra | Logs estruturados | < 30s para 1.000 clientes |
| Tempo de parse COTAHIST | Stopwatch no handler | < 5s para arquivo diário |
| Build time | CI pipeline | < 3 min |
| Erros não tratados em produção | Logs de exceção | 0 |

---

## Métricas de Processo

| Métrica | Meta |
|---|---|
| Tamanho médio de PR (linhas) | < 400 |
| Tempo médio de PR aberto até merge | < 24h |
| Testes quebrando em `main` | 0 |
| ADRs criados por decisão arquitetural | 1:1 |

---

## Instrumentação

Todos os eventos relevantes emitem logs estruturados com:

```json
{
  "timestamp": "2025-01-15T06:00:00Z",
  "level": "Information",
  "event": "CompraExecutada",
  "clientesProcessados": 150,
  "totalInvestido": 45000.00,
  "duracaoMs": 12340,
  "dataExecucao": "2025-01-15"
}
```

Métricas expostas via `/metrics` (Prometheus) na Fase 5.
