# Histórico de Prompts — InvestFlow

Prompts reutilizáveis versionados. Ver arquivos completos em `docs/ai/prompts/v1/`.

---

## v1 — Setup e Infraestrutura

### v1/setup-solucao.md
```
Crie a estrutura de solução .NET 8 para um Monolito Modular com Clean Architecture e MediatR.
A solução se chama InvestFlow.
Módulos: Clientes, Cestas, Compras, Distribuicao, Rebalanceamento, Custodia, IR.
Cada módulo deve ter as camadas Domain / Application / Infrastructure.
Entry point: InvestFlow.Api (Minimal APIs + Swagger + Serilog + OpenTelemetry).
Shared: InvestFlow.Shared (ValueObjects, abstrações compartilhadas).
Testes: InvestFlow.UnitTests e InvestFlow.IntegrationTests.
Use Pomelo.EntityFrameworkCore.MySql 8.0.
```

### v1/parse-cotahist.md
```
Baseado no arquivo diretrizes_teste_itau_v2/layout-cotahist-b3.md, gere um CotahistParser em C#.
Requisitos:
- Leitura posicional de campos (245 chars por linha)
- Processar apenas registros TIPREG = "01"
- Filtrar TPMERC 010 (mercado à vista) e 020 (fracionário)
- Filtrar CODBDI 02 (lote padrão) e 96 (mercado fracionário)
- Campos a extrair: CODNEG (ticker), DATPRE (data), PREULT (fechamento), PREABE, PREMAX, PREMIN
- Preços divididos por 100 (formato N(11,2) sem separador decimal)
- Retornar IEnumerable<CotacaoB3>
- Incluir testes xUnit com arquivo de exemplo inline
```

### v1/entidades-ef-core.md
```
Baseado no diagrama ER do desafio (diagrama-er-compra-programada.drawio) e nas regras de negócio,
gere as entidades EF Core 8.0 com Fluent API para MySQL via Pomelo.
Entidades necessárias: Cliente, ContaGrafica, CustodiaFilhote, CustodiaMaster,
CestaRecomendacao, CestaAtivo, OrdemCompra, OrdemCompraItem, Distribuicao,
SubscriptionExecution, IrDedoDuro, IrVenda.
Convenções: tabelas prefixadas por módulo (clientes_, cestas_, compras_, custodia_, ir_).
Use record para ValueObjects (CPF, ValorMonetario).
Adicione campo CreatedAt e UpdatedAt em todas as entidades.
```

---

## v1 — Módulo Clientes

### v1/handler-adesao.md
```
Gere o ExecutarAdesaoCommandHandler em C# com MediatR 12.
Baseado nas regras RN-001 a RN-006 do arquivo regras-negocio-detalhadas.md.
Requisitos:
- Validar CPF único (lançar exceção de domínio se duplicado)
- Validar valor mensal mínimo R$ 100,00 (usar constante ValorMensalMinimo)
- Criar ContaGrafica com número sequencial "FLH-XXXXXX"
- Criar CustodiaFilhote vinculada à ContaGrafica
- Usar EF Core + transação
- Publicar domain event ClienteAderiuEvent via MediatR notification
- Incluir testes unitários xUnit com Moq
```

---

## v1 — Motor de Compra

### v1/handler-executar-compra.md
```
Baseado nas regras RN-020 a RN-040 do arquivo regras-negocio-detalhadas.md
e no exemplo numérico completo da seção 3.2,
gere o ExecutarCompraProgramadaCommandHandler em C# com MediatR.
Fluxo:
1. Buscar clientes ativos e calcular 1/3 do aporte (TRUNCAR)
2. Buscar saldo CustodiaMaster (resíduos anteriores)
3. Carregar cotação de fechamento do COTAHIST (via ICotahistService)
4. Calcular quantidade a comprar por ativo (TRUNCAR(valor/cotacao) - saldo_master)
5. Separar lote padrão (múltiplos de 100) vs fracionário (sufixo F)
6. Registrar OrdemCompra na conta master
7. Distribuir proporcionalmente (TRUNCAR) para CustodiaFilhote de cada cliente
8. Atualizar preço médio ponderado por ativo por cliente
9. Calcular resíduos e atualizar CustodiaMaster
10. Para cada distribuição: publicar IrDedoDuroMessage no Kafka (0,005% do valor)
Use transação EF Core para passos 6-9.
Inclua testes unitários cobrindo: distribuição com resíduo, preço médio, ajuste lote padrão.
```

### v1/kafka-ir-producer.md
```
Gere o KafkaIrProducer em C# usando Confluent.Kafka 2.5.
Requisitos:
- Classe IrDedoDuroMessage: clienteId, ticker, quantidade, valorOperacao, valorIr, dataDistribuicao, correlationId
- Producer assíncrono com retry exponencial (3 tentativas, backoff 1s/2s/4s)
- Se todas as tentativas falharem, persistir em tabela ir_pendente para reprocessamento
- TLS configurável via IConfiguration
- Injeção de dependência via IKafkaIrProducer
- Incluir testes unitários mockando IProducer<string, string>
```

---

## v1 — Rebalanceamento

### v1/handler-rebalanceamento-cesta.md
```
Baseado nas regras RN-045 a RN-056 do arquivo regras-negocio-detalhadas.md,
gere o RebalancearPorMudancaDeCestaCommandHandler em C# com MediatR.
Fluxo para cada cliente ativo:
1. Identificar ativos que saíram da nova cesta → vender toda posição
2. Calcular valor total obtido nas vendas
3. Identificar novos ativos → comprar com valor proporcional
4. Rebalancear ativos que mudaram percentual
5. Verificar total de vendas do mês: se > R$20.000, calcular IR 20% sobre lucro líquido
6. Publicar IR no Kafka
7. Atualizar CustodiaFilhote e preço médio
Incluir testes com cenário: BBDC4 saiu, ABEV3 entrou, PETR4 mudou de 30% para 25%.
```

---

## v1 — Consultas

### v1/query-carteira.md
```
Gere o ConsultarCarteiraQueryHandler em C# com MediatR.
Response deve conter por ativo: ticker, quantidade, precoMedio, cotacaoAtual, valorTotal, pl, plPercentual.
Totais: valorTotalCarteira, plTotal, plTotalPercentual, valorTotalAportado.
Cotação atual: buscar do COTAHIST (último arquivo disponível).
P/L por ativo: (cotacaoAtual - precoMedio) * quantidade
P/L%: (cotacaoAtual - precoMedio) / precoMedio * 100
```

---

## v1 — Auditoria de Arquitetura

### v1/auditoria-arquitetura.md
```
Analise o código do projeto InvestFlow (monolito modular com Clean Architecture).
Verifique:
1. Há violação de Clean Architecture? (ex: Domain dependendo de Infrastructure)
2. Há dependência circular entre módulos?
3. Algum módulo referencia diretamente outro módulo em vez de usar MediatR?
4. Há overengineering ou underengineering?
5. Os cálculos financeiros (preço médio, IR, distribuição) seguem as fórmulas do enunciado?
6. Há operações de escrita sem transação EF Core?
7. Há async/await quebrado (.Result ou .Wait)?
Liste problemas por categoria com localização no código (arquivo:linha).
```
