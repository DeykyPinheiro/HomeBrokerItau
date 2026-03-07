# Non-Functional Requirements (NFR) — InvestFlow

## 1. Performance

| Requisito | Métrica | Observação |
|---|---|---|
| Latência p95 — consulta de carteira | ≤ 150ms | GET /clientes/{id}/carteira |
| Latência p95 — adesão/saída | ≤ 200ms | POST síncronos |
| Latência p95 — motor de compra | ≤ 60s para 10k clientes | Job assíncrono via Quartz |
| Throughput da API | ≥ 500 req/min em pico | Carga esperada dia 5/15/25 |
| Parse COTAHIST | ≤ 5s para arquivo diário (~5MB) | Leitura sequencial otimizada |

## 2. Escalabilidade

| Requisito | Meta |
|---|---|
| Clientes ativos simultâneos | 10.000 |
| Execução do motor de compra | < 60 segundos para 10k clientes |
| Volume de mensagens Kafka | 10k mensagens/dia (IR dedo-duro) |
| Crescimento esperado | Monolito modular suporta até ~50k clientes antes de split em serviços |

## 3. Segurança

| Requisito | Implementação |
|---|---|
| Autenticação | JWT Bearer (emissor: própria API) |
| Rate limiting | 100 req/min por IP + por clienteId |
| CPF em repouso | Armazenado com hash SHA-256 + salt; exibição mascarada na API |
| Kafka TLS | TLS habilitado no producer de IR; mensagens não contêm CPF em texto plano |
| Validação de input | FluentValidation em todos os Commands — rejeição antes de atingir o domínio |
| Headers HTTP | `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` |
| Secrets | Nunca em código-fonte — User Secrets local, variáveis de ambiente em produção |

## 4. Confiabilidade

| Requisito | Implementação |
|---|---|
| Idempotência | Todas as operações de escrita usam chave composta (clienteId + data) para evitar duplicação |
| SLA do motor de compra | 99,5% de execução nos dias 5/15/25 |
| Retry Kafka | Política de retry exponencial com 3 tentativas antes de dead-letter |
| Fallback COTAHIST | Se arquivo do dia não disponível, usar último arquivo válido disponível na pasta |
| Circuit Breaker | Aplicado no producer Kafka — se Kafka indisponível, job registra falha e agenda reprocessamento |
| Transações | Compra + Distribuição em transação única no EF Core — rollback completo em falha |

## 5. Observabilidade

| Requisito | Implementação |
|---|---|
| Logs estruturados | Serilog com sink Console (JSON) + File rotativo |
| Campos obrigatórios no log | `timestamp`, `level`, `module`, `clienteId` (quando aplicável), `correlationId` |
| Métricas expostas | `/metrics` via prometheus-net: `compras_executadas_total`, `valor_aportado_total`, `ir_gerado_total`, `distribuicoes_realizadas_total` |
| Tracing | OpenTelemetry com spans por handler MediatR e por job Quartz |
| Health check | `/health` com status de MySQL e Kafka |
| Alertas sugeridos | Motor de compra não executado no prazo; Kafka producer com falhas > 3x seguidas |

## 6. Manutenibilidade

| Requisito | Meta |
|---|---|
| Cobertura de testes | ≥ 70% (mínimo exigido) — meta interna: 80% nos módulos de domínio |
| Complexidade ciclomática | ≤ 10 por método |
| Acoplamento entre módulos | Apenas via MediatR (sem referência direta entre projetos de módulos distintos) |
| Migrations versionadas | Toda mudança de schema via `dotnet ef migrations add` — nunca alteração manual |

## 7. Compliance e Regulatório

| Requisito | Detalhe |
|---|---|
| IR dedo-duro (IRRF 0,005%) | Publicado em Kafka a cada distribuição — rastreabilidade para Receita Federal |
| IR na venda (20% sobre lucro) | Calculado quando vendas mensais > R$ 20.000 por cliente — publicado em Kafka |
| Retenção de dados | Histórico de execuções mantido indefinidamente (auditoria) |
| LGPD | CPF mascarado em logs; não compartilhado em mensagens Kafka |
