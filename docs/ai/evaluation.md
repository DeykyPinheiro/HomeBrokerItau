# Avaliação de IA — InvestFlow

## Objetivo

Registrar critérios, métricas e resultados da avaliação de assistentes de IA utilizados no desenvolvimento do InvestFlow.

---

## Modelos Avaliados

| Modelo | Uso | Status |
|---|---|---|
| Claude Sonnet 4.5 | Geração de código, ADRs, documentação | Adotado |
| GPT-4o | Revisão de regras de negócio | Trial |
| GitHub Copilot | Autocomplete em IDE | Adotado |

---

## Critérios de Avaliação

### 1. Qualidade do Código Gerado
- Compila sem erros na primeira tentativa
- Segue convenções do projeto (Clean Arch, CQRS)
- Cobertura de casos de borda
- Ausência de code smells óbvios

### 2. Aderência às Regras de Negócio
- Implementa corretamente a distribuição proporcional
- Calcula preço médio ponderado conforme especificação
- Trata resíduos do lote fracionário corretamente
- Aplica IR dedo-duro (0,005%) corretamente

### 3. Eficiência do Prompt
- Número de iterações até resultado satisfatório
- Tokens utilizados por tarefa
- Necessidade de correções manuais

---

## Resultados por Tarefa

### Fase 1 — Setup

| Tarefa | Modelo | Iterações | Qualidade |
|---|---|---|---|
| Estrutura de solução .NET | Claude | 1 | ★★★★★ |
| docker-compose.yml | Claude | 1 | ★★★★☆ |
| Configuração EF Core | Claude | 2 | ★★★★☆ |

### Fase 2 — Módulo Clientes

| Tarefa | Modelo | Iterações | Qualidade |
|---|---|---|---|
| Entidade Cliente | Claude | 1 | ★★★★★ |
| ExecutarAdesaoCommandHandler | Claude | 2 | ★★★★☆ |
| Testes unitários | Claude | 1 | ★★★★★ |

---

## Lições Aprendidas

- Prompts com contexto de domínio financeiro explícito produzem código mais correto
- Incluir regras de negócio numeradas no prompt reduz iterações
- Pedir ao modelo para "pensar passo a passo" antes de gerar código complexo melhora qualidade
- Revisão humana obrigatória para cálculos financeiros (preço médio, IR)

---

## Processo de Revisão

Todo código gerado por IA passa por:

1. Revisão manual pelo desenvolvedor
2. Execução dos testes unitários
3. Verificação das regras de negócio contra especificação
4. Code review (se aplicável)
