# Roadmap — HomeBrokerItau

## Status Atual: Fase 0 — Setup

---

## Fase 1 — MVP Base

**Objetivo**: Infraestrutura rodando, entidades definidas, endpoints básicos funcionando.

### Tarefas

| # | Tarefa | Branch | Status |
|---|---|---|---|
| 1.1 | Criar solução .NET 8 — estrutura Monolito Modular Clean Arch | `chore/setup-solucao` | Concluído |
| 1.2 | `docker-compose.yml` — MySQL 8 + Kafka + Zookeeper + Kafka UI | `chore/docker-infra` | Concluído |
| 1.3 | Configurar Serilog + OpenTelemetry + Swagger + Health checks | `chore/observability-base` | Concluído |
| 1.4 | Entidades EF Core + migrações iniciais (`clientes`, `cestas`, `custodias`, `compras`, `ir`) | `feature/entidades-ef-core` | Concluído |
| 1.5 | Parser COTAHIST — leitura posicional, filtro TPMERC 010/020, CODBDI 02/96 | `feature/cotahist-parser` | Concluído |
| 1.6 | Módulo Clientes — Adesão (RN-001 a RN-006), Saída (RN-007 a RN-010), Alterar Valor (RN-011 a RN-013) | `feature/modulo-clientes` | Concluído |
| 1.7 | Módulo Cestas — Cadastrar Top Five (RN-014 a RN-019), histórico | `feature/modulo-cestas` | Concluído |
| 1.8 | Testes unitários — cobertura ≥ 70% nos módulos Clientes e Cestas | `test/clientes-cestas` | Pendente |

**Prompts IA sugeridos para esta fase**:
- "Baseado no layout-cotahist-b3.md, gere um CotahistParser em C# com leitura posicional"
- "Baseado no diagrama ER, gere as entidades EF Core com configurações Fluent API para MySQL"
- "Gere o ExecutarAdesaoCommandHandler com MediatR, validação FluentValidation, e criação automática de ContaGrafica e CustodiaFilhote"

---

## Fase 2 — Motor de Compra

**Objetivo**: Motor de compra programada completo, com distribuição, resíduos e IR no Kafka.

### Tarefas

| # | Tarefa | Branch | Status |
|---|---|---|---|
| 2.1 | Scheduler Quartz.NET — jobs dias 5/15/25 com ajuste dia útil (RN-020 a RN-023) | `feature/scheduler-quartz` | Concluído |
| 2.2 | Motor — Agrupamento de clientes ativos e cálculo de aporte 1/3 (RN-024 a RN-026) | `feature/motor-agrupamento` | Concluído |
| 2.3 | Motor — Cálculo quantidade por ativo com COTAHIST + desconto saldo master (RN-027 a RN-030) | `feature/motor-calculo-compra` | Concluído |
| 2.4 | Motor — Separação lote padrão vs fracionário, ticker sufixo F (RN-031 a RN-033) | `feature/motor-lote-fracionario` | Concluído |
| 2.5 | Motor — Distribuição proporcional para custódias filhotes + resíduos (RN-034 a RN-040) | `feature/motor-distribuicao` | Concluído |
| 2.6 | Preço médio ponderado — atualização a cada compra por ativo por cliente (RN-041 a RN-044) | `feature/preco-medio` | Concluído |
| 2.7 | IR dedo-duro — cálculo 0,005% + Kafka producer assíncrono com retry | `feature/ir-dedo-duro-kafka` | Concluído |
| 2.8 | Motor de Compra Programada — Execução de Compra e Distribuição (RN-027 a RN-040) | `feature/motor-execucao-compra` | Concluído |
| 2.9 | Endpoint admin — trigger manual do motor (para testes) | `feature/admin-trigger-compra` | Concluído |
| 2.10 | Testes integração — fluxo completo de compra com TestContainers (MySQL + Kafka) | `test/motor-compra-integracao` | Concluído |

**Prompts IA sugeridos para esta fase**:
- "Baseado em regras-negocio-detalhadas.md RN-034 a RN-040, gere o DistribuicaoService com cálculo TRUNCAR proporcional e controle de resíduo"
- "Gere o KafkaIrProducer com Confluent.Kafka, retry exponencial, e schema da mensagem IrDedoDuroMessage"
- "Gere o QuartzJob de compra programada que respeita dia útil para dias 5/15/25"

---

## Fase 3 — Rebalanceamento + Consultas

**Objetivo**: Rebalanceamento automático, consultas de carteira/rentabilidade, IR na venda.

### Tarefas

| # | Tarefa | Branch | Status |
|---|---|---|---|
| 3.1 | Módulo Rebalanceamento — por mudança de cesta (RN-045 a RN-062) | `feature/rebalanceamento-cesta` | Concluído |
| 3.2 | Módulo Rebalanceamento — por desvio de proporção (RN-057 a RN-060) | `feature/rebalanceamento-desvio` | Concluído |
| 3.3 | IR na venda — verificação R$ 20.000/mês, cálculo 20% lucro líquido, publicação Kafka | `feature/ir-venda` | Pendente |
| 3.4 | Consulta Carteira — ativos, quantidades, preço médio, valor atual, P/L por ativo e total | `feature/consulta-carteira` | Pendente |
| 3.5 | Consulta Rentabilidade — histórico de evolução, rentabilidade %, saldo total | `feature/consulta-rentabilidade` | Pendente |
| 3.6 | Testes — rebalanceamento com casos de borda (ativo saiu, entrou, mudou %) | `test/rebalanceamento` | Concluícoo |

**Prompts IA sugeridos para esta fase**:
- "Baseado nas RN-045 a RN-056 e no exemplo numérico do rebalanceamento, gere o RebalancearPorMudancaDeCestaCommandHandler"
- "Gere a query ConsultarCarteiraQuery que retorna P/L por ativo usando cotação atual do COTAHIST vs preço médio armazenado"

---

## Fase 4 — Produção e Qualidade

**Objetivo**: Observabilidade completa, CI/CD, documentação final, auditoria de arquitetura.

### Tarefas

| # | Tarefa | Branch | Status |
|---|---|---|---|
| 4.1 | Prometheus metrics completas — dashboard Grafana (opcional) | `chore/prometheus-metrics` | Pendente |
| 4.2 | GitHub Actions CI — build + test + cobertura mínima 70% | `chore/ci-github-actions` | Pendente |
| 4.3 | Architecture Fitness Functions — testes que garantem Domain não depende de Infra | `test/arch-fitness-functions` | Pendente |
| 4.4 | ADRs finais + revisão de documentação | `docs/adrs-finais` | Pendente |
| 4.5 | Auditoria IA — prompt: "Analise o projeto: viola Clean Arch? Há deps circulares?" | `chore/auditoria-ia` | Pendente |
| 4.6 | Rate limiting — middleware ASP.NET Core (100 req/min por IP e por clienteId) | `feature/rate-limiting` | Pendente |
| 4.7 | Gravar vídeo de demonstração e publicar no YouTube | — | Pendente |

---

## Critérios de Aceite Geral

- [ ] Todos os endpoints do desafio funcionando (Swagger demonstrável)
- [ ] Motor de compra executa corretamente nos dias 5/15/25 (ajuste dia útil)
- [ ] Distribuição proporcional com resíduos corretos
- [ ] Preço médio calculado e atualizado corretamente
- [ ] IR dedo-duro publicado no Kafka a cada distribuição
- [ ] IR na venda calculado quando vendas > R$ 20.000/mês
- [ ] Rebalanceamento por mudança de cesta funcionando
- [ ] Cobertura de testes ≥ 70%
- [ ] Swagger completo com exemplos de request/response
- [ ] docker-compose up -d sobe tudo sem intervenção manual
- [ ] README com instruções claras de execução