# Módulos — InvestFlow

Cada módulo é independente e se comunica via MediatR. Nenhum módulo referencia diretamente outro módulo.

---

## 1. Módulo Clientes

**Responsabilidade**: Gerenciar ciclo de vida do cliente (adesão, saída, alteração de valor mensal).

### Entidades
- `Cliente` — dados cadastrais, valor mensal, status ativo
- `ContaGrafica` — conta escritural do cliente (número "FLH-XXXXXX")

### Commands
- `ExecutarAdesaoCommand` — cria cliente + conta gráfica + custódia filhote
- `ExecutarSaidaCommand` — marca cliente como inativo
- `AlterarValorMensalCommand` — atualiza valor de aporte

### Queries
- `ConsultarClienteQuery` — dados do cliente por ID

### Domain Events
- `ClienteAderiuEvent`
- `ClienteSaiuEvent`

---

## 2. Módulo Cestas

**Responsabilidade**: Gerenciar a cesta de recomendação Top Five (5 ações + percentuais).

### Entidades
- `CestaRecomendacao` — cesta com data de ativação/desativação
- `CestaAtivo` — ativo individual (ticker + percentual)

### Commands
- `CadastrarCestaCommand` — cria nova cesta e desativa a anterior
- `AtivarCestaCommand` — ativa cesta específica

### Queries
- `ConsultarCestaAtivaQuery`
- `ConsultarHistoricoCestasQuery`

### Domain Events
- `CestaAlteradaEvent` — ouvido pelo módulo Rebalanceamento

---

## 3. Módulo Compras

**Responsabilidade**: Motor de compra programada — execução nos dias 5/15/25.

### Entidades
- `OrdemCompra` — ordem consolidada na conta master
- `OrdemCompraItem` — item individual (ticker, quantidade, preço)
- `SubscriptionExecution` — registro de execução por data (idempotência)

### Commands
- `ExecutarCompraProgramadaCommand` — fluxo completo de compra + distribuição

### Domain Services
- `CalculadoraDistribuicao` — calcula proporção e resíduos
- `CalculadoraPrecoMedio` — atualiza preço médio ponderado

### Infrastructure
- `CotahistParser` — lê arquivo COTAHIST e extrai cotações
- `QuartzCompraJob` — job agendado para dias 5/15/25

---

## 4. Módulo Distribuição

**Responsabilidade**: Distribuir ativos da conta master para custódias filhotes.

### Entidades
- `Distribuicao` — registro de distribuição por cliente por ativo
- `CustodiaMaster` — posição consolidada da corretora (resíduos)
- `CustodiaFilhote` — posição individual do cliente

### Commands
- `DistribuirAtivosCommand` — chamado internamente pelo módulo Compras

### Domain Services
- `GerenciadorResiduos` — controla saldo master entre execuções

---

## 5. Módulo Rebalanceamento

**Responsabilidade**: Rebalancear carteiras quando cesta muda ou há desvio de proporção.

### Commands
- `RebalancearPorMudancaDeCestaCommand` — vende ativos que saíram, compra novos
- `RebalancearPorDesvioProporcaoCommand` — ajusta ativos fora da proporção alvo

### Domain Services
- `CalculadoraDesvio` — identifica ativos fora da proporção alvo
- `CalculadoraIrVenda` — calcula IR 20% se vendas > R$ 20.000/mês

---

## 6. Módulo Custódia

**Responsabilidade**: Consultar posições, calcular P/L e rentabilidade.

### Queries
- `ConsultarCarteiraQuery` — posição atual + P/L por ativo
- `ConsultarRentabilidadeQuery` — histórico de evolução

### Domain Services
- `CalculadoraPL` — (cotação atual - preço médio) × quantidade
- `CalculadoraRentabilidade` — % de valorização vs aporte total

---

## 7. Módulo IR

**Responsabilidade**: Calcular e publicar IR dedo-duro e IR sobre vendas.

### Entidades
- `IrDedoDuro` — registro de IR 0,005% por distribuição
- `IrVenda` — registro de IR 20% sobre lucro (vendas > R$ 20.000/mês)
- `IrPendente` — fallback quando Kafka falha

### Commands
- `PublicarIrDedoDuroCommand`
- `PublicarIrVendaCommand`

### Infrastructure
- `KafkaIrProducer` — producer assíncrono com retry

---

## Comunicação Entre Módulos

```
Cestas
  └─► CestaAlteradaEvent
        └─► Rebalanceamento.RebalancearPorMudancaDeCestaCommandHandler

Compras
  └─► CompraExecutadaEvent
        └─► IR.PublicarIrDedoDuroEventHandler

Rebalanceamento
  └─► RebalanceExecutadoEvent
        └─► IR.PublicarIrVendaEventHandler (se houve venda)
```

---

## Shared Kernel (InvestFlow.Shared)

### ValueObjects
- `Cpf` — validação + formatação
- `ValorMonetario` — sempre `decimal`, operações seguras
- `Ticker` — código do ativo (ex: "PETR4")

### Abstrações
- `IUnitOfWork` — abstração de transação
- `IDomainEvent` — marker interface para eventos de domínio

### Enums
- `StatusCliente` — Ativo, Inativo
- `TipoMercado` — Vista, Fracionario
- `StatusExecucao` — Pendente, Executado, Falhou

---

## Regras de Isolamento

| Permitido | Proibido |
|---|---|
| Módulo A publica evento via MediatR | Módulo A chama diretamente método de Módulo B |
| Módulo B ouve evento de Módulo A | Módulo A referencia namespace de Módulo B |
| Shared kernel usado por todos | Módulo A acessa DbSet de entidade de Módulo B |
