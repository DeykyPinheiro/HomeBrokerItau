# Git Workflow — InvestFlow

Estratégia: **Trunk-Based Development**

---

## Branches

| Branch | Uso | Regras |
|---|---|---|
| `main` | Branch principal — sempre verde e deployável | Nunca commitar direto; apenas via PR |
| `feature/<descricao>` | Nova funcionalidade | Máx. 2-3 dias de vida; ≤ 400 linhas por PR |
| `fix/<descricao>` | Correção de bug | Idem feature |
| `chore/<descricao>` | Infra, docker, CI, configuração | Idem feature |
| `docs/<descricao>` | Apenas documentação | Pode commitar direto no main se for só .md |
| `test/<descricao>` | Adição de testes sem mudança de lógica | Idem feature |

Exemplos de nomes:
```
feature/motor-compra-programada
feature/modulo-rebalanceamento
fix/calculo-residuo-distribuicao
fix/ajuste-dia-util-sabado
chore/docker-kafka-ui
docs/adr-005-quartz
test/motor-compra-integracao
```

---

## Fluxo de Trabalho

```
main
  │
  ├── feature/modulo-clientes
  │     ├── commits atômicos (conventional commits)
  │     └── PR → code review → squash merge → main
  │
  ├── feature/cotahist-parser
  │     └── PR → squash merge → main
  │
  └── fix/calculo-preco-medio
        └── PR → squash merge → main
```

### Passo a passo

1. Criar branch a partir do `main` atualizado
```bash
git checkout main && git pull
git checkout -b feature/nome-da-feature
```

2. Desenvolver com commits atômicos (Conventional Commits)
```bash
git add -p
git commit -m "feat(clientes): adicionar endpoint de adesão"
```

3. Antes do PR, sincronizar com main
```bash
git fetch origin
git rebase origin/main
```

4. Abrir PR:
   - Título segue Conventional Commits
   - Descrição: o que muda, por que, como testar
   - Linkar issues/ADRs relacionados
   - Máximo 400 linhas alteradas (exceto migrations e arquivos gerados)

5. Merge via **Squash** no main
   - Mensagem do squash = título do PR
   - Branch deletada após merge

---

## Regras de PR

- [ ] Build passando
- [ ] Testes passando (`dotnet test`)
- [ ] Cobertura não regrediu abaixo de 70%
- [ ] Swagger atualizado se endpoint novo/alterado
- [ ] `state.local.md` atualizado (localmente)
- [ ] ADR criado se decisão arquitetural relevante
- [ ] Nenhum secret em código

---

## Commits

Formato: `<tipo>(<escopo>): <descrição em português, minúsculas>`

```
feat(compras): implementar distribuição proporcional com resíduos
fix(ir): corrigir alíquota de 0,005% para decimal correto
test(cestas): adicionar testes de validação de percentuais
chore(docker): adicionar kafka-ui ao docker-compose
docs(adrs): criar ADR-003 MySQL + EF Core
refactor(cotahist): extrair leitura de campos para método privado
```

---

## Proteções do `main`

- Branch protection: require PR
- Require status checks: build + tests
- Require linear history (no merge commits)
- Delete branch on merge: ativado

---

## Hotfix (se necessário)

```bash
git checkout main && git pull
git checkout -b fix/nome-do-bug-critico
# corrigir
git push -u origin fix/nome-do-bug-critico
# abrir PR prioritário com label "hotfix"
```
