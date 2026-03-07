# Guidelines — InvestFlow

## 1. Convenções de Código (C#)

### Naming

| Elemento | Convenção | Exemplo |
|---|---|---|
| Classes / Interfaces / Records | PascalCase | `ExecutarCompraCommand`, `IClienteRepository` |
| Métodos / Propriedades | PascalCase | `ExecutarAsync`, `ValorMensal` |
| Variáveis locais / parâmetros | camelCase | `totalAportes`, `clienteId` |
| Campos privados | _camelCase (underscore) | `_mediator`, `_dbContext` |
| Constantes | PascalCase | `ValorMensalMinimo` |
| Arquivos | `NomeDaClasse.cs` — um tipo público por arquivo | `ExecutarCompraCommandHandler.cs` |
| Namespaces | `InvestFlow.<Modulo>.<Camada>` | `InvestFlow.Compras.Application` |

### Estrutura de arquivos por módulo

```
Modulo/
├── Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   └── Enums/
├── Application/
│   ├── Commands/
│   │   ├── ExecutarCompra/
│   │   │   ├── ExecutarCompraCommand.cs
│   │   │   ├── ExecutarCompraCommandHandler.cs
│   │   │   └── ExecutarCompraCommandValidator.cs
│   └── Queries/
│       └── ConsultarCarteira/
│           ├── ConsultarCarteiraQuery.cs
│           └── ConsultarCarteiraQueryHandler.cs
├── Infrastructure/
│   ├── Persistence/
│   └── Kafka/
└── ModuloRegistration.cs      # Extension method para DI
```

### Regras gerais

- Sem comentários óbvios — o código deve ser autoexplicativo
- Sem magic numbers — use constantes ou ValueObjects
- Máximo 200 linhas por classe; acima disso, refatore
- Sem `var` em tipos não óbvios
- `async/await` em toda a cadeia — nunca `.Result` ou `.Wait()`
- Nunca capturar `Exception` genérica sem re-throw ou log estruturado
- Use `record` para DTOs e ValueObjects imutáveis
- Prefira `IReadOnlyCollection<T>` a `List<T>` em assinaturas públicas

---

## 2. Commits (Conventional Commits)

Formato: `<tipo>(<escopo>): <descrição curta>`

| Tipo | Quando usar |
|---|---|
| `feat` | Nova funcionalidade |
| `fix` | Correção de bug |
| `refactor` | Refatoração sem mudança de comportamento |
| `test` | Adicionar ou corrigir testes |
| `docs` | Documentação |
| `chore` | Configuração, build, CI |
| `perf` | Melhoria de performance |

Exemplos:
```
feat(clientes): adicionar endpoint de adesão com criação de conta gráfica
fix(compras): corrigir cálculo de residuo na distribuição fracionária
test(ir): adicionar testes unitários para cálculo IR dedo-duro
docs(adr): adicionar ADR-005 Quartz.NET como scheduler
refactor(cotahist): extrair parser para CotahistParser service
chore(docker): adicionar kafka-ui ao docker-compose
```

Regras:
- Descrição em português, minúsculas, sem ponto final
- Máximo 72 caracteres na primeira linha
- Use corpo do commit para decisões não óbvias
- Um commit = uma mudança coesa (não "vários ajustes")

---

## 3. Branches

Estratégia: **Trunk-Based Development** — ver [docs/process/git-workflow.md](process/git-workflow.md)

| Padrão | Uso |
|---|---|
| `main` | Sempre verde, deployável |
| `feature/<descricao-curta>` | Nova funcionalidade |
| `fix/<descricao-curta>` | Correção de bug |
| `chore/<descricao-curta>` | Infra, configuração |
| `docs/<descricao-curta>` | Apenas documentação |

Exemplos:
```
feature/motor-compra-programada
feature/modulo-rebalanceamento
fix/calculo-residuo-distribuicao
docs/adr-kafka-ir
```

Regras:
- Branches curtas — máximo 2-3 dias de vida
- PR com ≤ 400 linhas alteradas (exceto migrations)
- Merge via squash no `main`

---

## 4. Testes

### Nomenclatura de testes

Padrão: `Metodo_Cenario_ResultadoEsperado`

```csharp
[Fact]
public async Task ExecutarCompra_QuandoNaoHaCotacaoDisponivel_DeveLancarException()

[Fact]
public async Task CalcularProporcao_ComTresClientes_DeveRetornarProporcaoCorreta()

[Theory]
[InlineData(100, 3, 33)] // valor, divisor, esperado
public void DividirEmParcelas_DeveArredondarParaBaixo(...)
```

### Pirâmide de testes

| Tipo | Foco | Ferramenta | Meta de cobertura |
|---|---|---|---|
| Unitário | Domain + Application handlers | xUnit + Moq | ≥ 80% |
| Integração | Repositórios + Kafka producer | TestContainers | Fluxos críticos |
| E2E | Fluxo completo de compra | TestContainers + HttpClient | Cenário principal |

### O que testar obrigatoriamente

- Cálculo de proporção e distribuição de ativos (incluindo resíduos)
- Cálculo de preço médio ponderado
- Ajuste de dia útil (sábado/domingo → segunda-feira)
- Parser COTAHIST (filtros de TPMERC e CODBDI)
- Cálculo IR dedo-duro (0,005%)
- Regras de IR na venda (isenção < R$ 20.000)
- Validações de adesão (CPF duplicado, valor mínimo)
- Motor de compra com resíduo na custódia master

---

## 5. Uso de IA no Projeto

### Princípios

- Toda geração de código com IA deve ser revisada antes do commit
- Cálculos financeiros (IR, preço médio, distribuição) devem ter cobertura de testes — nunca confiar só na IA
- Prompts reutilizáveis devem ser versionados em `docs/ai/prompts/`
- Se a IA gerar um ADR, revise antes de commitar

### Fluxo recomendado

1. Contexto: passe o arquivo de regras de negócio relevante + schema ER
2. Instrução: seja específico — "implemente o handler X baseado nas regras RN-024 a RN-038"
3. Validação: rode os testes antes de aceitar
4. Versione: salve o prompt usado em `docs/ai/prompts/v1/`

Ver: [docs/ai/model-card.md](ai/model-card.md)

---

## 6. Documentação de Código

- Não adicione `/// <summary>` em todo método — apenas em públicos não óbvios
- Decisões arquiteturais vão em ADRs, não em comentários inline
- Se você precisou de um comentário para explicar o `why`, considere um ADR
- Swagger/OpenAPI: anote todos os endpoints com `Summary`, `Description` e exemplos de erro

---

## 7. Segurança

- Nunca commitar secrets, connection strings ou tokens — use User Secrets localmente em um arquivo .env que ficará na raiz HomeBrokerItau/.env
- CPF deve ser tratado como dado sensível — não logar em texto plano
- Validar e sanitizar todos os inputs antes de processar
- Headers de segurança: `X-Content-Type-Options`, `X-Frame-Options` no middleware

---

## 8. Observabilidade

- Todo handler MediatR deve logar início e fim com `ILogger<T>` estruturado
- Erros de negócio são `Warning`; erros inesperados são `Error`
- Inclua `clienteId`, `correlationId` em todos os logs relevantes
- Não logar dados sensíveis (CPF completo, valor de IR individual)
