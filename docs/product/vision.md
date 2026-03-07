# Visão do Produto — InvestFlow

## Problema

Investidores pessoa física encontram barreiras para investir sistematicamente em renda variável:

- Falta de disciplina para aportar mensalmente
- Dificuldade em diversificar com valores pequenos
- Custo emocional de decidir "quando" e "quanto" comprar de cada ativo
- Complexidade de calcular IR e obrigações fiscais

## Solução

InvestFlow é um produto de **compra programada de ações** que automatiza todo o ciclo de investimento:

1. Cliente define um valor mensal de aporte
2. Sistema executa compras nos dias 5, 15 e 25 de cada mês (1/3 do aporte por execução)
3. Ativos são selecionados pela equipe de Research (cesta Top Five — 5 ações com percentuais)
4. Distribuição proporcional entre clientes com rastreio individual de custódia
5. IR calculado e reportado automaticamente

## Proposta de Valor

| Para | Que | InvestFlow | Diferente de |
|---|---|---|---|
| Investidor PF | Quer investir em ações sem complexidade | Automatiza compras e obrigações fiscais | Corretoras tradicionais que exigem decisão manual |
| Equipe Research | Define carteira recomendada | Executa a cesta automaticamente para todos os clientes | Planilhas manuais de rebalanceamento |

## Usuários

### Investidor (Cliente)
- Pessoa física, 25–45 anos
- Renda de R$ 3.000–15.000/mês
- Primeiro contato com renda variável ou investidor pouco experiente
- Aporte entre R$ 100 e R$ 5.000/mês

### Administrador (Research)
- Analista ou gestor da corretora
- Define e atualiza a cesta Top Five
- Monitora execuções e corrige falhas

## Escopo do MVP

**Inclui:**
- Adesão e saída de clientes
- Gestão da cesta Top Five
- Motor de compra programada (dias 5/15/25)
- Distribuição proporcional e custódia individual
- Rebalanceamento por mudança de cesta
- IR dedo-duro via Kafka
- Consulta de posição e P/L

**Não inclui (pós-MVP):**
- App mobile
- Múltiplas cestas por cliente
- Aportes extraordinários
- Rebalanceamento automático por desvio (sem troca de cesta)
- Integração com corretora real (ordem de mercado)

## Métricas de Sucesso

Ver `docs/product/metrics.md`
