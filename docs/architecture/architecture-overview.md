# Architecture Overview — HomeBrokerItau

> Documento de referência obrigatória para qualquer implementação neste projeto.
> Todo agente de IA ou desenvolvedor deve ler este arquivo antes de escrever código.

---

## 1. Padrões Adotados

| Padrão | Aplicação |
|---|---|
| **Monolito Modular** | Módulos independentes como Class Libraries separadas, comunicação apenas via MediatR |
| **Clean Architecture** | Domain / Application / Infrastructure dentro de cada módulo |
| **DDD (Domain-Driven Design)** | Entidades ricas com comportamento, ValueObjects tipados, Domain Events |
| **CQRS** | Commands (escrita) e Queries (leitura) separados via MediatR |
| **.NET 8 / C# 12** | Runtime e linguagem obrigatórios |

---

## 2. Regras de Dependência entre Camadas (NUNCA violar)

```
Domain         ← não depende de NADA externo (nem EF Core, nem MediatR, nem Kafka)
Application    ← depende de Domain; depende de interfaces (abstrações) definidas em Application/Interfaces/
Infrastructure ← depende de Application; implementa as interfaces; usa EF Core, Kafka, arquivos
API            ← depende de Application (Commands/Queries via MediatR); NUNCA acessa Infrastructure diretamente
```

### Proibições explícitas:
- ❌ Domain **nunca** referencia EF Core, MediatR, Kafka, HttpClient ou qualquer framework
- ❌ Application **nunca** instancia classes concretas de Infrastructure
- ❌ Um módulo **nunca** referencia diretamente outro módulo (ex: `Clientes` não importa `Custodia`)
- ❌ Infrastructure **nunca** é referenciada por Domain
- ❌ Lógica de negócio **nunca** fica em Controllers, Endpoints ou Jobs — fica nos Handlers
- ❌ `DbContext` **nunca** é injetado em Domain ou Application diretamente — use interfaces de repositório

### Comunicação entre módulos:
- ✅ Via `IMediator.Send()` (Commands/Queries) ou `IMediator.Publish()` (Domain Events/Notifications)
- ✅ Via `HomeBrokerItau.Shared` (ValueObjects e abstrações compartilhadas)
- ❌ Nunca via referência direta de projeto entre módulos

---

## 3. Estrutura de Projetos

```
HomeBrokerItau/
├── src/
│   ├── HomeBrokerItau/                    ← API entry point (Minimal APIs)
│   ├── HomeBrokerItau.Shared/             ← Shared Kernel (ValueObjects, interfaces base)
│   ├── HomeBrokerItau.Modules.Clientes/
│   ├── HomeBrokerItau.Modules.Cestas/
│   ├── HomeBrokerItau.Modules.Compras/
│   ├── HomeBrokerItau.Modules.Distribuicao/
│   ├── HomeBrokerItau.Modules.Rebalanceamento/
│   ├── HomeBrokerItau.Modules.Custodia/
│   └── HomeBrokerItau.Modules.IR/
└── tests/
    ├── HomeBrokerItau.UnitTests/
    └── HomeBrokerItau.IntegrationTests/
```

---

## 4. Estrutura Interna de Cada Módulo

```
HomeBrokerItau.Modules.<Modulo>/
├── Domain/
│   ├── Entities/              ← Entidades ricas com comportamento (não anêmicas)
│   ├── ValueObjects/          ← Records imutáveis tipados
│   ├── Enums/
│   └── Events/                ← Domain Events (INotification do MediatR)
├── Application/
│   ├── Commands/
│   │   └── <NomeAcao>/
│   │       ├── <NomeAcao>Command.cs
│   │       ├── <NomeAcao>CommandHandler.cs
│   │       └── <NomeAcao>CommandValidator.cs    ← FluentValidation
│   ├── Queries/
│   │   └── <NomeConsulta>/
│   │       ├── <NomeConsulta>Query.cs
│   │       └── <NomeConsulta>QueryHandler.cs
│   └── Interfaces/
│       └── I<Entidade>Repository.cs    ← abstração implementada na Infra
├── Infrastructure/
│   ├── Persistence/
│   │   ├── <Entidade>Configuration.cs    ← Fluent API EF Core
│   │   └── <Entidade>Repository.cs        ← implementa a interface
│   └── Kafka/                 ← apenas no módulo IR
└── <Modulo>Registration.cs    ← extension method IServiceCollection
```

---

## 5. Convenções de Código (C#)

| Elemento | Convenção | Exemplo |
|---|---|---|
| Classes / Interfaces / Records | PascalCase | `ExecutarAdesaoCommand`, `IClienteRepository` |
| Métodos / Propriedades | PascalCase | `ExecutarAsync`, `ValorMensal` |
| Variáveis locais / parâmetros | camelCase | `totalAportes`, `clienteId` |
| Campos privados | _camelCase | `_mediator`, `_dbContext` |
| Constantes | PascalCase | `ValorMensalMinimo` |
| Namespaces | `InvestFlow.<Modulo>.<Camada>` | `InvestFlow.Clientes.Domain` |
| Arquivos | Um tipo público por arquivo | `ExecutarAdesaoCommandHandler.cs` |

### Regras obrigatórias:
- `async/await` em toda a cadeia — nunca `.Result` ou `.Wait()`
- `record` para DTOs, Commands, Queries e ValueObjects imutáveis
- Máx 200 linhas por classe; máx 30 linhas por método — refatore se exceder
- Sem comentários óbvios — o código deve ser autoexplicativo
- Sem magic numbers — use constantes ou ValueObjects
- Sem `var` em tipos não óbvios
- Prefira `IReadOnlyCollection<T>` a `List<T>` em assinaturas públicas
- Nunca capturar `Exception` genérica sem re-throw ou log estruturado

---

## 6. DDD — Entidades Ricas (não anêmicas)

Entidades devem ter **comportamento**, não apenas propriedades:

```csharp
// ✅ CORRETO — comportamento na entidade
public class Cliente : Entity
{
    public CPF CPF { get; private set; }
    public ValorMonetario ValorMensal { get; private set; }
    public bool Ativo { get; private set; }

    private Cliente() { } // EF Core

    public static Cliente Criar(CPF cpf, string nome, string email, ValorMonetario valorMensal)
    {
        return new Cliente { CPF = cpf, Nome = nome, Email = email, ValorMensal = valorMensal, Ativo = true };
    }

    public void Sair() => Ativo = false;

    public void AlterarValorMensal(ValorMonetario novoValor) => ValorMensal = novoValor;
}

// ❌ ERRADO — entidade anêmica (comportamento vazou para o handler)
public class Cliente : Entity
{
    public CPF CPF { get; set; }
    public bool Ativo { get; set; }
}
```

ValueObjects são records imutáveis com validação:

```csharp
// ✅ CORRETO
public record ValorMonetario : ValueObject
{
    public decimal Valor { get; }

    public ValorMonetario(decimal valor)
    {
        if (valor < 0) throw new ArgumentException("Valor monetário não pode ser negativo.");
        Valor = valor;
    }
}
```

---

## 7. CQRS — Fluxo Completo de um Command

```
HTTP POST /clientes/adesao
    ↓
Minimal API Endpoint (HomeBrokerItau/Endpoints/ClientesEndpoints.cs)
    ↓ IMediator.Send(command)
MediatR Pipeline:
    → LoggingBehavior        (loga início + correlationId)
    → ValidationBehavior     (FluentValidation — rejeita com 400 se inválido)
    → TransactionBehavior    (abre transação EF Core)
    → ExecutarAdesaoCommandHandler
          ↓ domain logic
          Cliente.Criar(...)
          ContaGrafica.Criar(...)
          ↓
          IClienteRepository.AddAsync(cliente)
          ↓
          IMediator.Publish(new ClienteAderiuEvent(...))  ← Domain Event
    ← TransactionBehavior    (commit)
    ← LoggingBehavior        (loga fim + duração)
    ↓
HTTP 201 Created
```

---

## 8. Pipeline Behaviors (ordem obrigatória)

Registrar na seguinte ordem:

1. `LoggingBehavior<TRequest, TResponse>` — todo request
2. `ValidationBehavior<TRequest, TResponse>` — todo request com validator registrado
3. `TransactionBehavior<TRequest, TResponse>` — apenas Commands (não Queries)

---

## 9. Registro de Módulos (DI)

Cada módulo expõe um extension method:

```csharp
namespace HomeBrokerItau.Clientes;

public static class ClientesRegistration
{
    public static IServiceCollection AddClientesModule(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ClientesRegistration).Assembly));
        services.AddValidatorsFromAssembly(typeof(ClientesRegistration).Assembly);
        services.AddScoped<IClienteRepository, ClienteRepository>();
        return services;
    }
}
```

O Program.cs da API chama todos:

```csharp
builder.Services
    .AddSharedModule()
    .AddClientesModule()
    .AddCestasModule()
    .AddComprasModule()
    .AddDistribuicaoModule()
    .AddRebalanceamentoModule()
    .AddCustodiaModule()
    .AddIRModule();
```

---

## 10. Testes

| Tipo | Foco | Ferramenta |
|---|---|---|
| Unitário | Domain + Application Handlers | xUnit + Moq + FluentAssertions |
| Integração | Repositórios + Kafka Producer | xUnit + TestContainers |

Nomenclatura obrigatória:

```csharp
[Fact]
public async Task MetodoOuCenario_Condicao_ResultadoEsperado()
```

### O que SEMPRE testar:
- Cálculo de proporção e distribuição (incluindo resíduos)
- Cálculo de preço médio ponderado
- Ajuste de dia útil (sábado/domingo → próxima segunda)
- Parser COTAHIST (filtros TPMERC e CODBDI)
- Cálculo IR dedo-duro (0,005%)
- Regras IR na venda (isenção < R$ 20.000)
- Validações de adesão (CPF duplicado, valor mínimo)

---

## 11. Observabilidade

- Todo handler MediatR loga início e fim com `ILogger<T>` estruturado via LoggingBehavior
- Warning para erros de negócio; Error para erros inesperados
- Incluir `clienteId` e `correlationId` em todos os logs relevantes
- Nunca logar CPF completo ou valor de IR individual

---

## 12. Segurança

- Secrets e connection strings nunca no código — usar `.env` em HomeBrokerItau/.env
- CPF é dado sensível — nunca logar em texto plano
- Validar e sanitizar todos os inputs antes de processar
- Headers de segurança: X-Content-Type-Options, X-Frame-Options no middleware

---

## Referências Internas

- [docs/guidelines.md](../guidelines.md) — convenções detalhadas de código e commits
- [docs/tech-stack.md](../tech-stack.md) — pacotes, versões e justificativas
- [docs/adrs/ADR-001-monolito-modular.md](../adrs/ADR-001-monolito-modular.md)
- [docs/adrs/ADR-002-mediatr-cqrs.md](../adrs/ADR-002-mediatr-cqrs.md)
- [docs/adrs/ADR-007-clean-architecture.md](../adrs/ADR-007-clean-architecture.md)
- [docs/architecture/modules.md](modules.md) — responsabilidades de cada módulo
- [diretrizes_teste_itau_v2/regras-negocio-detalhadas.md](../../diretrizes_teste_itau_v2/regras-negocio-detalhadas.md) — regras de negócio (RN-001+)

---

> **⚠️ ATENÇÃO**: Qualquer desvio deste documento deve ser discutido antes da implementação.



