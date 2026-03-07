# Git Workflow — InvestFlow

## Estratégia: Trunk-Based Development

Branch principal: `main` — sempre deployável, sempre verde.

---

## Branches

| Tipo | Padrão | Exemplo | Duração |
|---|---|---|---|
| Feature | `feat/<descricao>` | `feat/modulo-clientes-adesao` | < 2 dias |
| Bug fix | `fix/<descricao>` | `fix/calculo-preco-medio-residuo` | < 1 dia |
| Chore | `chore/<descricao>` | `chore/atualizar-efcore-9` | < 1 dia |
| Docs | `docs/<descricao>` | `docs/adr-008-rate-limiting` | < 1 dia |
| Hotfix | `hotfix/<descricao>` | `hotfix/ir-dedo-duro-zero` | Imediato |

Branches de longa duração são proibidas. Se uma feature demora mais de 2 dias, dividir em subtarefas menores.

---

## Commits

### Formato: Conventional Commits

```
<tipo>(<escopo>): <descrição imperativa em inglês>

[corpo opcional — explica o porquê, não o quê]

[rodapé opcional — refs, breaking changes]
```

### Tipos permitidos

| Tipo | Quando usar |
|---|---|
| `feat` | Nova funcionalidade |
| `fix` | Correção de bug |
| `test` | Adição/correção de testes |
| `refactor` | Refatoração sem mudança de comportamento |
| `chore` | Atualização de dependências, configs |
| `docs` | Documentação |
| `perf` | Melhoria de performance |
| `ci` | Pipeline CI/CD |

### Exemplos

```
feat(clientes): adicionar ExecutarAdesaoCommandHandler com criação de ContaGrafica

fix(compras): corrigir cálculo de resíduo quando a quantidade é arredondada para zero

test(ir): adicionar testes unitários para cálculo de IR dedo-duro 0,005%

chore: atualizar EF Core da versão 8.0 para 9.0
```

### Regras

- Descrição em portugues, imperativo, lowercase, sem ponto final
- Escopo = nome do módulo (clientes, cestas, compras, ir, custodia, rebalanceamento)
- Máximo 72 caracteres na primeira linha
- Commits atômicos: um commit = uma mudança lógica

---

## Fluxo de Trabalho

```
1. Criar branch a partir de main
   git checkout -b feat/modulo-clientes-adesao

2. Desenvolver em commits pequenos e frequentes
   git add -p   # staged hunks, não arquivos inteiros
   git commit -m "feat(clientes): add Cliente entity with ContaGrafica"

3. Manter atualizado com main
   git fetch origin
   git rebase origin/main   # rebase, nunca merge

4. Push e abrir PR
   git push origin feat/modulo-clientes-adesao

5. PR aprovado → Squash merge em main
   Título do squash = título do PR (Conventional Commit)

6. Deletar branch após merge
```

---

## Pull Requests

### Tamanho ideal
- Máx 400 linhas alteradas por PR
- PRs grandes devem ser divididos em PRs menores sequenciais

### Template de descrição

```markdown
## O que foi feito
[descrição clara do que foi implementado]

## Por que foi feito assim
[decisões tomadas; ADR criado se necessário]

## Como testar
[passos para testar manualmente ou via testes]

## Checklist
- [ ] Testes passando
- [ ] Definition of Done cumprida
- [ ] Self-review realizado
```

---

## Proteção do `main`

- Push direto para `main` proibido
- PRs requerem pelo menos 1 aprovação
- CI deve estar verde (build + testes) antes do merge
- Squash merge obrigatório (histórico linear)

---

## Tags e Releases

```
v<major>.<minor>.<patch>

v1.0.0  — Fase 1 concluída (setup + estrutura)
v2.0.0  — Fase 2 concluída (módulo clientes)
v3.0.0  — MVP funcional (motor de compra)
```

Formato semântico: BREAKING.FEATURE.BUGFIX
