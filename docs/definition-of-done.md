# Definition of Done (DoD) — InvestFlow

Uma tarefa só está **concluída** quando todos os critérios abaixo forem atendidos.

---

## Critérios Obrigatórios

### Código
- [ ] Compila sem erros e sem warnings
- [ ] Segue as convenções de naming e estrutura definidas em [guidelines.md](guidelines.md)
- [ ] Sem magic numbers — use constantes ou ValueObjects
- [ ] Sem `.Result` ou `.Wait()` em código async
- [ ] Valores monetários usam `decimal` (nunca `float`/`double`)
- [ ] Sem secrets ou connection strings em código-fonte

### Testes
- [ ] Testes unitários escritos para toda lógica de domínio nova ou alterada
- [ ] Cobertura total do projeto não regrediu abaixo de **70%**
- [ ] Casos de borda cobertos: resíduos, dia útil, CPF duplicado, valor mínimo
- [ ] Cálculos financeiros validados com exemplos numéricos do enunciado (`regras-negocio-detalhadas.md`)
- [ ] `dotnet test` passa sem falhas localmente

### API / Contrato
- [ ] Swagger atualizado — novo endpoint tem `Summary`, `Description`, exemplos de erro
- [ ] Idempotência implementada em operações de escrita (chave composta no banco)
- [ ] Validação FluentValidation em todo Command novo
- [ ] Respostas de erro seguem o padrão `{ "erro": "...", "codigo": "..." }`

### Banco de Dados
- [ ] Toda mudança de schema feita via `dotnet ef migrations add`
- [ ] Migration testada com `dotnet ef database update` do zero
- [ ] Sem alteração manual de schema

### Mensageria (se aplicável)
- [ ] Publicação Kafka em transação com operação principal (ou tabela outbox)
- [ ] Schema da mensagem documentado

### Documentação
- [ ] `docs/state.local.md` atualizado com o que foi implementado
- [ ] ADR criado se a tarefa envolveu decisão arquitetural relevante
- [ ] Commit segue Conventional Commits

### Git
- [ ] Branch criada a partir do `main` atualizado
- [ ] PR com título em Conventional Commits
- [ ] PR com ≤ 400 linhas alteradas (exceto migrations)
- [ ] Build e testes passando no PR

---

## Critérios Adicionais para Features de Motor (Compra / Rebalanceamento)

- [ ] Job Quartz não executa em duplicidade — idempotência por `(dataExecucao, tipoJob)` no banco
- [ ] Fallback de COTAHIST implementado — se arquivo do dia não existe, usa o último disponível
- [ ] IR calculado e publicado no Kafka a cada distribuição
- [ ] Resíduos da custódia master atualizados corretamente
- [ ] Log estruturado com `clienteId` e `correlationId` em cada etapa do motor

---

## O que NÃO é Definition of Done

- Código funcionando só localmente (deve funcionar com `docker-compose up -d`)
- Testes comentados ou com `[Skip]` sem justificativa documentada
- PR aberto com "WIP" sem label explícita
- Swagger com exemplos vagos ou incorretos
