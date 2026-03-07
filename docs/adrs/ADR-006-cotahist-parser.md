# ADR-006 — Parser COTAHIST posicional customizado

**Status**: Accepted  
**Data**: 2026-02-28  
**Autor**: —

---

## Contexto

O sistema precisa ler e interpretar o arquivo COTAHIST da B3 — arquivo TXT com layout posicional de **245 caracteres por linha**. Precisamos escolher entre implementar um parser próprio ou usar uma biblioteca de terceiros.

Opções avaliadas:
1. **Parser posicional custom** — implementação própria em C# com substring por posição
2. **FileHelpers** — biblioteca .NET para arquivos de largura fixa
3. **CsvHelper** — focado em CSV, não em largura fixa

## Decisão

Implementar um **parser posicional customizado** em C# sem dependência de biblioteca de terceiros.

## Justificativa

- O layout do COTAHIST é bem definido e estável (especificação oficial B3)
- Implementação trivial com `string.Substring(inicio, tamanho).Trim()`
- Sem dependência extra — zero risco de breaking change de terceiro
- Código 100% legível com constantes nomeadas para cada campo:

```csharp
private static class Layout
{
    public const int TipReg_Inicio = 0;   public const int TipReg_Tam = 2;
    public const int DatPre_Inicio = 2;   public const int DatPre_Tam = 8;
    public const int CodBdi_Inicio = 10;  public const int CodBdi_Tam = 2;
    public const int CodNeg_Inicio = 12;  public const int CodNeg_Tam = 12;
    public const int TpMerc_Inicio = 24;  public const int TpMerc_Tam = 3;
    public const int PreUlt_Inicio = 108; public const int PreUlt_Tam = 13;
    // ...
}
```

- Preços no arquivo têm 2 casas decimais implícitas — dividir por 100:
```csharp
decimal.Parse(linha[PreUlt_Inicio..][..PreUlt_Tam]) / 100m
```

## Filtros Aplicados

| Campo | Valores aceitos | Motivo |
|---|---|---|
| `TIPREG` | `"01"` apenas | Apenas registros de detalhe (ignorar header/trailer) |
| `TPMERC` | `"010"` (mercado à vista) e `"020"` (fracionário) | Ignorar opções, futuros, etc. |
| `CODBDI` | `"02"` (lote padrão) e `"96"` (fracionário) | Ignorar FIIs, BDRs, etc. |

## Localização dos arquivos

```
cotacoes/
├── COTAHIST_D20260205.TXT   ← arquivo diário
├── COTAHIST_D20260215.TXT
└── COTAHIST_D20260225.TXT
```

Estratégia de seleção: **último arquivo disponível** na pasta (ordenado por data no nome). Se o arquivo do dia não existe, usa o mais recente.

## Consequências

**Positivas**:
- Zero dependências externas para o parser
- Layout explícito e auditável via constantes nomeadas
- Fácil de testar com strings inline nos testes unitários

**Negativas**:
- Se a B3 mudar o layout (historicamente raro), o parser precisa ser atualizado manualmente

## Referências

- [diretrizes_teste_itau_v2/layout-cotahist-b3.md](../../diretrizes_teste_itau_v2/layout-cotahist-b3.md)
- Layout oficial B3: https://www.b3.com.br/pt_br/market-data-e-indices/servicos-de-dados/market-data/historico/mercado-a-vista/cotacoes-historicas/
