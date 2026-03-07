# Threat Model — InvestFlow

Referência: [docs/security/threat-model.md](security/threat-model.md) (versão detalhada)

## Atores

| Ator | Nível de confiança | Superfície de ataque |
|---|---|---|
| Cliente autenticado | Médio | API REST (endpoints `/api/v1/clientes/*`) |
| Administrador autenticado | Alto | API REST (endpoints `/api/v1/admin/*`) |
| Scheduler interno (Quartz) | Confiável | Job interno — sem exposição HTTP |
| Kafka consumer externo (Receita Federal) | Baixo | Tópico `ir-dedo-duro` |
| Atacante externo | Zero | API pública |

---

## Vetores de Ameaça e Mitigações

| ID | Ameaça | Impacto | Probabilidade | Mitigação |
|---|---|---|---|---|
| T-001 | DDoS / Flood na API | Alto | Média | Rate limiting: 100 req/min por IP e por clienteId via ASP.NET Core Rate Limiter |
| T-002 | Autenticação fraca / JWT adulterado | Alto | Baixa | JWT com algoritmo RS256; validação de `iss`, `aud`, `exp`; sem chave simétrica hardcoded |
| T-003 | Enumeração de clienteId (IDOR) | Médio | Média | Validar que `clienteId` do JWT corresponde ao recurso solicitado em todos os endpoints do cliente |
| T-004 | Injeção via CPF ou valor mensal | Alto | Baixa | FluentValidation com regex CPF + tipo decimal validado antes de atingir o domínio |
| T-005 | Vazamento de dados fiscais no Kafka | Alto | Baixa | TLS no broker; mensagens não contêm CPF em texto plano; apenas `clienteId` + valor IR |
| T-006 | Execução duplicada de compra (idempotência) | Alto | Média | Chave composta `(dataExecucao, tipo)` com constraint UNIQUE no banco; verificação antes de executar |
| T-007 | Parser COTAHIST com arquivo malformado | Médio | Média | Validação de layout (comprimento de linha = 245 chars, TIPREG = "01"); fallback para último arquivo válido |
| T-008 | Prompt injection (futuro — se IA no produto) | Médio | Baixa | Sandbox de prompts; model card rigoroso; nunca executar output de IA diretamente como código |
| T-009 | Secrets expostos no repositório | Crítico | Baixa | `.gitignore` para `appsettings.*.json`; User Secrets localmente; env vars em produção |
| T-010 | Manipulação de preço médio / IR via replay | Alto | Baixa | Todas as operações financeiras têm `timestamp` + `correlationId` auditável; replay detectado via idempotência |
| T-011 | Kafka broker indisponível — perda de mensagens IR | Alto | Média | Retry exponencial (3x); se falhar, persistir em tabela `ir_pendente` para reprocessamento |
| T-012 | Exposição de CPF em logs | Médio | Alta | Log policy: mascarar CPF (`123.***.***-**`); revisar com grep antes de cada PR |

---

## Controles de Segurança Implementados

### Autenticação e Autorização
- JWT Bearer com validação de assinatura e claims
- Separação de roles: `cliente` e `admin`
- Endpoints admin protegidos com policy `RequireAdminRole`

### Proteção de Dados
- CPF armazenado com hash SHA-256 + salt fixo por ambiente
- CPF mascarado em todas as respostas de API
- Campos sensíveis excluídos de logs via Serilog destructuring policy

### Validação de Entrada
- FluentValidation em todos os Commands MediatR
- Rejeição de requests antes de atingir domain layer
- Valores monetários: sempre `decimal`, nunca `float`/`double`

### Infraestrutura
- Kafka com TLS habilitado no producer
- MySQL com usuário de aplicação com permissões mínimas (sem `DROP`, `CREATE`)
- Segredos via `dotnet user-secrets` localmente; variáveis de ambiente em produção

### Rate Limiting
```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", o =>
    {
        o.PermitLimit = 100;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 0;
    });
});
```

---

## Dados Sensíveis no Sistema

| Dado | Classificação | Tratamento |
|---|---|---|
| CPF | Pessoal identificável (LGPD) | Hash em repouso; mascarado em API e logs |
| Valor de aporte | Financeiro | Não logado individualmente |
| Valor IR por cliente | Fiscal | Kafka com TLS; sem CPF junto |
| Email | Pessoal | Armazenado em texto; não exposto em logs |

---

## Checklist de Segurança (por PR)

- [ ] Nenhum secret ou connection string no código
- [ ] CPF não aparece em texto plano em logs
- [ ] Novos endpoints validam ownership (`clienteId` do JWT == recurso)
- [ ] Inputs validados com FluentValidation
- [ ] Novas mensagens Kafka não contêm dados sensíveis desnecessários
