# Definition of Done — InvestFlow

Uma tarefa só é considerada concluída quando **todos** os critérios abaixo forem atendidos.

---

## Código

- [ ] Compila sem warnings
- [ ] Sem `var` (tipos explícitos em todo o código)
- [ ] Sem comentários desnecessários
- [ ] Sem `Console.WriteLine` ou `Debug.WriteLine`
- [ ] Sem código morto ou `TODO` não rastreados
- [ ] Nomes em portugues (entidades, métodos, variáveis)
- [ ] Convenções do `guidelines.md` seguidas

## Testes

- [ ] Testes unitários para toda lógica de domínio (calculadoras, value objects)
- [ ] Testes unitários para todo Command Handler
- [ ] Cobertura ≥ 80% no módulo alterado
- [ ] Todos os testes passam (`dotnet test`)
- [ ] Nenhum teste marcado como `[Ignore]` ou `Skip` sem justificativa em comentário de issue

## Regras de Negócio

- [ ] Todas as RNs relevantes do módulo verificadas contra a especificação
- [ ] Casos de borda testados (valor zero, aporte insuficiente para 1 lote, cliente sem posição)
- [ ] Cálculos financeiros (preço médio, IR, distribuição) revisados manualmente

## Segurança

- [ ] Nenhum dado pessoal (CPF, nome) em logs
- [ ] Nenhuma credencial em código ou string literal
- [ ] Input validado com FluentValidation
- [ ] Autorização verificada no handler quando aplicável

## Banco de Dados

- [ ] Migration criada para toda alteração de schema
- [ ] Migration testada (`dotnet ef database update`) em ambiente local
- [ ] Índices adicionados para colunas usadas em filtros frequentes
- [ ] Sem `SaveChanges` fora de `IUnitOfWork`

## Pull Request

- [ ] Branch com nome no padrão: `feat/`, `fix/`, `chore/`, `docs/`
- [ ] Título do PR descreve o que foi feito (não "fix bug")
- [ ] Linked à issue/task correspondente
- [ ] Self-review realizado antes de abrir para revisão
- [ ] Sem conflitos com `main`

## Documentação

- [ ] ADR criado se decisão arquitetural foi tomada
- [ ] `docs/ai/prompts/` atualizado se novo prompt reutilizável foi criado
- [ ] `state.local.md` atualizado com contexto atual (não commitado)

---

## Critérios Adicionais por Tipo de Tarefa

### Nova Feature (módulo novo ou endpoint novo)
- [ ] Swagger/OpenAPI documenta o endpoint
- [ ] Teste de integração com `TestContainers` (a partir da Fase 3)

### Bug Fix
- [ ] Teste que reproduz o bug adicionado antes da correção
- [ ] Root cause documentado no PR description

### Refactoring
- [ ] Comportamento externo idêntico verificado pelos testes existentes
- [ ] Nenhum teste alterado para "passar" após refactor
