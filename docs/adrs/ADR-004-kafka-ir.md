# ADR-004 — Apache Kafka para publicação de IR dedo-duro

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O sistema deve calcular e reportar o **IR dedo-duro (IRRF 0,005%)** a cada distribuição de ativos ao cliente. Essa informação precisa ser enviada para a Receita Federal (ou sistema downstream). Precisamos decidir o mecanismo de comunicação.

Opções avaliadas:
1. **Chamada HTTP síncrona** para sistema externo de IR
2. **Kafka** — mensageria assíncrona
3. **Banco de dados** — tabela auditável consultada por sistema externo

## Decisão

Usar **Apache Kafka** via **Confluent.Kafka 2.5+** para publicar eventos de IR no tópico `ir-dedo-duro`.

## Justificativa

- O desafio técnico exige Kafka explicitamente
- Desacopla o sistema de compra do sistema fiscal — falha no Kafka não bloqueia a distribuição de ativos
- Rastreabilidade: cada evento tem `correlationId`, `clienteId`, `ticker`, `valorOperacao`, `valorIr`, `dataDistribuicao`
- Volume previsível: ~10k mensagens/dia (uma por cliente por ativo por data de compra) — Kafka lida com isso trivialmente

## Schema da Mensagem (tópico: `ir-dedo-duro`)

```json
{
  "correlationId": "uuid-v4",
  "clienteId": 1,
  "ticker": "PETR4",
  "quantidade": 8,
  "valorOperacao": 280.00,
  "valorIr": 0.014,
  "dataDistribuicao": "2026-02-05T00:00:00Z",
  "dataExecucao": "2026-02-05T10:32:17Z"
}
```

## Estratégia de Resiliência

```
Tentativa 1 → falha → aguarda 1s
Tentativa 2 → falha → aguarda 2s
Tentativa 3 → falha → aguarda 4s
Todas falharam → persistir em tabela ir_pendente (fallback)
```

Job de reprocessamento verifica `ir_pendente` a cada 15 minutos.

**Nota**: CPF não está incluído na mensagem Kafka — apenas `clienteId`. Sistema downstream faz o join para atender LGPD.

## Configuração

```json
{
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "TopicIR": "ir-dedo-duro",
    "SecurityProtocol": "Plaintext",
    "Acks": "all",
    "EnableIdempotence": true
  }
}
```

`Acks: all` + `EnableIdempotence: true` garante entrega exatamente-uma-vez no broker.

## Consequências

**Positivas**:
- Distribuição de ativos não bloqueia por falha no Kafka
- Mensagens auditáveis e reprocessáveis
- TLS configurável para produção

**Negativas**:
- Requer Kafka rodando localmente (mitigado via docker-compose)
- Consistência eventual — IR pode ser entregue com pequeno delay após a distribuição

## Referências

- [docs/tech-stack.md](../tech-stack.md)
- [docs/threat-model.md](../threat-model.md) — T-005, T-011
- Confluent.Kafka: https://github.com/confluentinc/confluent-kafka-dotnet
