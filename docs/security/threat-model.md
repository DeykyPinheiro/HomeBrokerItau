# Modelo de Ameaças — InvestFlow

## Metodologia: STRIDE

---

## Ativos a Proteger

| Ativo | Classificação | Impacto se Comprometido |
|---|---|---|
| CPF dos clientes | Dados Pessoais Sensíveis (LGPD) | Alto — infração regulatória + dano reputacional |
| Valor de aporte mensal | Confidencial | Médio — exposição financeira do cliente |
| Posição em custódia | Confidencial | Alto — permite manipulação de saldo |
| Cotações COTAHIST | Interno | Médio — compras a preços incorretos |
| Credenciais JWT | Crítico | Alto — acesso não autorizado ao sistema |
| Conexão MySQL | Crítico | Alto — acesso total aos dados |
| Credenciais Kafka | Crítico | Alto — injeção de eventos IR falsos |

---

## Diagrama de Fluxo de Dados

```
[Cliente]
   │ HTTPS + JWT
   ▼
[API REST] ──── [MediatR Pipeline] ──── [Handlers]
                                             │
                                        [EF Core]
                                             │
                                          [MySQL]

[Quartz Job] ──► [MediatR] ──► [CotahistParser] ──► [Arquivo COTAHIST]
                                     │
                               [KafkaProducer] ──► [Kafka: ir-dedo-duro]
```

---

## Análise STRIDE

### S — Spoofing (Falsificação de Identidade)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Autenticação falsa na API | Token JWT forjado | Assinatura RS256; validade curta (15min) |
| Job executor não autorizado | Acesso direto ao endpoint de execução | Endpoint de job não exposto publicamente; autenticação interna |
| Produtor Kafka malicioso | Conexão sem autenticação ao Kafka | SASL/SCRAM no Kafka; ACLs por tópico |

### T — Tampering (Adulteração)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Modificação de arquivo COTAHIST | Arquivo substituído por atacante | Hash SHA-256 do arquivo verificado antes do parse |
| Adulteração de registro de custódia | SQL injection via EF Core | EF Core usa queries parametrizadas; sem SQL raw |
| Modificação de evento Kafka em trânsito | Man-in-the-middle no broker | TLS obrigatório no canal Kafka |

### R — Repudiation (Repúdio)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Cliente nega adesão | Ausência de log auditável | Log imutável de adesão com timestamp + IP + user-agent |
| Operador nega alteração de cesta | Sem rastreabilidade | Audit trail em tabela `auditoria_cestas` com user_id |
| Sistema nega execução de compra | Falha de log | `SubscriptionExecution` persiste resultado de cada execução |

### I — Information Disclosure (Divulgação de Informação)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Exposição de CPF em logs | `logger.LogInformation($"CPF: {cpf}")` | CPF hasheado nos logs (SHA-256 primeiros 8 chars) |
| Stack trace em resposta de erro | Exception não tratada retorna 500 com detalhes | Global exception handler retorna apenas mensagem genérica |
| Dados de outros clientes via query | IDOR em endpoint de custódia | Validar `clienteId` do token == `clienteId` da query |
| Senhas em variáveis de ambiente | `printenv` expõe credenciais | Secrets via Docker secrets / Azure Key Vault; nunca em env vars |
| Conexão MySQL sem TLS | Dados em trânsito expostos | `SslMode=Required` na connection string |

### D — Denial of Service (Negação de Serviço)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Flood na API | Muitas requisições por IP | Rate limiting: 100 req/min por IP (ASP.NET Core Rate Limiting) |
| Execução duplicada do job de compra | Job executado múltiplas vezes no mesmo dia | Idempotência via `SubscriptionExecution` (unique constraint data+tipo) |
| Kafka lag infinito | Producer sem limite de retry | Max retry = 3; DLQ para mensagens que falham |
| Query sem paginação | `GET /clientes` retorna 1M registros | Paginação obrigatória (máx 100 por página); EF Core `.Take(100)` |

### E — Elevation of Privilege (Elevação de Privilégio)

| Ameaça | Vetor | Mitigação |
|---|---|---|
| Cliente acessa dados de outro cliente | JWT com `clienteId` adulterado | Validar claim `sub` do JWT em todo handler que recebe `clienteId` |
| Usuário comum executa compra manual | Endpoint sem autorização de role | Endpoint de execução manual requer role `Admin` |
| SQL injection para DBA access | Input não sanitizado | EF Core parametrizado; sem `FromSqlRaw` com input de usuário |

---

## Controles de Segurança Implementados

### Autenticação e Autorização
- JWT Bearer com RS256
- Claims obrigatórios: `sub` (clienteId), `role`, `exp`
- Middleware de validação em todos os endpoints protegidos

### Proteção de Dados Pessoais (LGPD)
- CPF armazenado como hash SHA-256 (não reversível para consulta)
- CPF original apenas em trânsito (HTTPS) e em memória no handler
- Logs sem dados pessoais identificáveis

### Segurança da Infraestrutura
- MySQL com TLS obrigatório
- Kafka com SASL/SCRAM + TLS
- Secrets nunca em código ou variáveis de ambiente plaintext
- Docker containers sem privilégio root

### Validação de Entrada
- FluentValidation em todos os Commands
- Tamanho máximo de payload: 64KB
- Tipos fortemente tipados (sem `object` ou `dynamic`)

---

## Riscos Residuais Aceitos

| Risco | Justificativa |
|---|---|
| COTAHIST sem assinatura digital | B3 não fornece assinatura; mitigado por validação de formato e range de preço |
| Sem MFA no MVP | Fora do escopo do teste técnico; listado no roadmap Fase 5 |
| Auditoria em tabela relacional (não imutável) | Solução adequada para MVP; Kafka audit log em produção real |
