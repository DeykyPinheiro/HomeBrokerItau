# Model Card — IA no Desenvolvimento do InvestFlow

## Modelos Utilizados

| Modelo | Provedor | Janela de contexto | Uso principal |
|---|---|---|---|
| Claude Sonnet 4.5 | Anthropic | 200k tokens | Geração de código, revisão arquitetural, ADRs |
| Gemini 1.5 Pro | Google | 1M tokens | Ingestão de arquivos grandes (COTAHIST layout, diagramas, regras de negócio completas) |
| GPT-4o | OpenAI | 128k tokens | Revisão de lógica financeira, segunda opinião |

---

## Uso de IA no Ciclo de Desenvolvimento

### O que a IA faz neste projeto

| Tarefa | Modelo preferido | Risco | Mitigação |
|---|---|---|---|
| Geração de handlers MediatR | Claude / Gemini | Hallucination em regras de negócio | Validar contra regras-negocio-detalhadas.md + testes |
| Geração de testes unitários | Claude | Casos de borda esquecidos | Revisar cobertura com coverlet |
| Parser COTAHIST | Claude + layout B3 no contexto | Layout mal interpretado | Testes com arquivo TXT real da B3 |
| Cálculos financeiros (IR, PM) | Claude | Erro de arredondamento ou fórmula | Testes com exemplos numéricos do enunciado |
| Geração de ADRs | Claude | Decisão equivocada documentada | Revisão humana antes de commitar |
| Análise de breaking changes | Gemini | Lista incompleta | Complementar com release notes oficial |
| Auditoria arquitetural | Claude | Falso positivo ou negativo | Validar sugestão antes de refatorar |
| Documentação de API (Swagger) | Claude | Exemplos incorretos | Validar com Postman/Bruno |

---

## Limitações Conhecidas

| Limitação | Impacto | Ação necessária |
|---|---|---|
| Hallucination em cálculos de IR | Pode gerar fórmula incorreta de IRRF 0,005% ou IR 20% sobre lucro | Sempre validar com testes usando exemplos numéricos do enunciado |
| Contexto "esquece" regras anteriores em sessões longas | Handler pode contradizer RN de sessão anterior | Repassar o arquivo de regras relevante a cada prompt |
| Geração de código sem consideração de transações EF Core | Dados inconsistentes em falha parcial | Revisar rollback em todos os handlers de escrita |
| Nomes de variáveis em inglês quando domínio é em português | Inconsistência com o glossário do projeto | Instruir explicitamente no prompt: "use nomenclatura do glossário" |
| Versões de pacotes NuGet desatualizadas | Código gerado pode usar API deprecated | Verificar versão com `dotnet list package --outdated` após geração |

---

## Estratégia de Contexto

### Para sessões longas (Gemini 1M tokens)

Carregar no contexto inicial:
1. `diretrizes_teste_itau_v2/regras-negocio-detalhadas.md`
2. `diretrizes_teste_itau_v2/exemplos-contratos-api.md`
3. `diretrizes_teste_itau_v2/layout-cotahist-b3.md`
4. `docs/tech-stack.md`
5. `docs/guidelines.md`
6. `docs/architecture/modules.md`
7. Schema ER atual (dump do EF Core migrations)

### Para sessões focadas (Claude 200k tokens)

Carregar apenas o módulo relevante:
- Regras do módulo específico (ex: RN-034 a RN-040 para distribuição)
- Código existente do módulo
- Testes já escritos

### RAG Local (índice para buscas)

Ver: [docs/ai/rag-architecture.md](ai/rag-architecture.md)

---

## Prompts Versionados

Todos os prompts reutilizáveis estão em: [docs/ai/prompts/](ai/prompts/)

Histórico de uso: [docs/prompt-history.md](prompt-history.md)

---

## Critérios de Aceitação de Código Gerado por IA

Antes de commitar qualquer código gerado por IA:

- [ ] Código compila sem warnings
- [ ] Testes passam (`dotnet test`)
- [ ] Cálculos financeiros validados manualmente com os exemplos numéricos do enunciado
- [ ] Sem secrets hardcoded
- [ ] Nomes seguem o glossário do domínio (glossario-compra-programada.md)
- [ ] Transações EF Core presentes em operações compostas
- [ ] Prompt salvo em `docs/ai/prompts/v1/` se for reutilizável

---

## Métricas de Eficácia da IA (rastrear manualmente)

| Métrica | Meta | Como medir |
|---|---|---|
| Taxa de aproveitamento de código gerado | ≥ 70% sem refatoração significativa | Estimativa subjetiva por feature |
| Bugs introduzidos por IA (encontrados em review) | ≤ 1 por feature | Rastrear em state.local.md |
| Tempo economizado vs escrita manual | — | Estimativa por tarefa |
