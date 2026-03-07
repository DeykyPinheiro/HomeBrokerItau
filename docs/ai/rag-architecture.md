# RAG Architecture — InvestFlow

## Contexto

O InvestFlow utiliza uma abordagem de RAG (Retrieval-Augmented Generation) para fornecer contexto de domínio ao assistente de IA durante o desenvolvimento, evitando alucinações nas regras de negócio financeiras.

---

## Documentos como Base de Conhecimento

Os seguintes documentos são fornecidos como contexto para o modelo de IA:

```
docs/
├── guidelines.md           → Convenções de código
├── nfr.md                  → Requisitos não-funcionais
├── tech-stack.md           → Stack e versões
├── adrs/                   → Decisões arquiteturais
│   ├── ADR-001 a ADR-007
└── architecture/
    ├── overview.md         → Modelo C4
    └── modules.md          → Contratos dos módulos
```

Fontes externas:
```
diretrizes_teste_itau_v2/
├── regras-negocio-detalhadas.md   → RNs numeradas
├── fluxos-detalhados.md           → Fluxos de processo
└── glossario.md                   → Termos do domínio
```

---

## Estratégia de Prompt com RAG

### Template Base

```
<contexto>
[conteúdo dos docs relevantes]
</contexto>

<tarefa>
[descrição da tarefa]
</tarefa>

<restricoes>
- Use C# 12 / .NET 8
- Siga Clean Architecture conforme ADR-007
- Implemente via MediatR conforme ADR-002
- Não use comentários no código
- Não use var
</restricoes>
```

### Seleção de Documentos por Tarefa

| Tarefa | Documentos a incluir |
|---|---|
| Novo Command Handler | guidelines.md + módulo relevante de modules.md + RNs do módulo |
| Nova entidade de domínio | guidelines.md + ADR-007 + glossário |
| Query com EF Core | ADR-003 + guidelines.md (seção queries) |
| Integração Kafka | ADR-004 + nfr.md (seção resiliência) |
| Testes unitários | guidelines.md (seção testes) + handler implementado |

---

## Chunks de Contexto Reutilizáveis

Ver `docs/ai/prompts/` para prompts versionados prontos para uso.

---

## Limitações e Mitigações

| Limitação | Mitigação |
|---|---|
| Janela de contexto limitada | Dividir tarefas grandes em subtarefas menores |
| Alucinação em cálculos financeiros | Sempre revisar manualmente cálculos de IR, preço médio, distribuição |
| Modelo desconhece formato COTAHIST | Incluir spec do formato no prompt ao trabalhar com parser |
| Desatualização do modelo | Especificar versões exatas no prompt (ex: "EF Core 9.0") |
