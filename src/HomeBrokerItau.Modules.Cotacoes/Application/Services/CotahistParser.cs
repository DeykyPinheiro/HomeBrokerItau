using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Domain.Enums;

namespace HomeBrokerItau.Modules.Cotacoes.Application.Services;

public class CotahistParser : ICotahistParser
{
    // Layout posicional COTAHIST (base 0)
    private static class Layout
    {
        public const int TamanhoLinha = 245;

        public const int TipReg_Inicio = 0;   public const int TipReg_Tam = 2;   // Tipo registro (filtrar apenas "01")
        public const int DatPre_Inicio = 2;   public const int DatPre_Tam = 8;   // Data pregão (AAAAMMDD)
        public const int CodBdi_Inicio = 10;  public const int CodBdi_Tam = 2;   // Código BDI (filtrar "02" ou "96")
        public const int CodNeg_Inicio = 12;  public const int CodNeg_Tam = 12;  // Ticker
        public const int TpMerc_Inicio = 24;  public const int TpMerc_Tam = 3;   // Tipo mercado (filtrar "010" ou "020")
        public const int NomRes_Inicio = 27;  public const int NomRes_Tam = 12;  // Nome resumido empresa
        public const int PreAbe_Inicio = 56;  public const int PreAbe_Tam = 13;  // Preço abertura
        public const int PreMax_Inicio = 69;  public const int PreMax_Tam = 13;  // Preço máximo
        public const int PreMin_Inicio = 82;  public const int PreMin_Tam = 13;  // Preço mínimo
        public const int PreMed_Inicio = 95;  public const int PreMed_Tam = 13;  // Preço médio
        public const int PreUlt_Inicio = 108; public const int PreUlt_Tam = 13;  // Preço fechamento
        public const int TotNeg_Inicio = 147; public const int TotNeg_Tam = 5;   // Número de negócios
        public const int QuaTot_Inicio = 152; public const int QuaTot_Tam = 18;  // Quantidade total
        public const int VolTot_Inicio = 170; public const int VolTot_Tam = 18;  // Volume total
    }

    // Filtros aceitos
    private const string TipoRegistroDetalhe = "01";
    private static readonly HashSet<string> TiposMercadoAceitos = new() { "010", "020" };
    private static readonly HashSet<string> CodigosBdiAceitos = new() { "02", "96" };

    public async IAsyncEnumerable<Cotacao> ParseAsync(string filePath, CancellationToken ct = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo COTAHIST não encontrado: {filePath}", filePath);

        using var reader = new StreamReader(filePath);
        string? linha;

        while ((linha = await reader.ReadLineAsync(ct)) != null)
        {
            if (ct.IsCancellationRequested)
                yield break;

            var cotacao = ParseLinha(linha);
            if (cotacao != null)
                yield return cotacao;
        }
    }

    public Cotacao? ParseLinha(string linha)
    {
        // Ignorar linhas com tamanho incorreto
        if (linha.Length < Layout.TamanhoLinha)
            return null;

        // Filtro TIPREG - apenas registros de detalhe ("01")
        var tipoRegistro = linha.Substring(Layout.TipReg_Inicio, Layout.TipReg_Tam);
        if (tipoRegistro != TipoRegistroDetalhe)
            return null;

        // Filtro TPMERC - apenas Vista (010) ou Fracionario (020)
        var tipoMercadoStr = linha.Substring(Layout.TpMerc_Inicio, Layout.TpMerc_Tam);
        if (!TiposMercadoAceitos.Contains(tipoMercadoStr))
            return null;

        // Filtro CODBDI - apenas Lote Padrao (02) ou Fracionario (96)
        var codigoBdi = linha.Substring(Layout.CodBdi_Inicio, Layout.CodBdi_Tam);
        if (!CodigosBdiAceitos.Contains(codigoBdi))
            return null;

        // Parse dos campos
        var dataPregao = ParseData(linha.Substring(Layout.DatPre_Inicio, Layout.DatPre_Tam));
        var ticker = linha.Substring(Layout.CodNeg_Inicio, Layout.CodNeg_Tam).Trim();
        var tipoMercado = ParseTipoMercado(tipoMercadoStr);
        var nomeEmpresa = linha.Substring(Layout.NomRes_Inicio, Layout.NomRes_Tam).Trim();

        // Parse dos preços (dividir por 100 para converter 2 casas decimais implícitas)
        var precoAbertura = ParsePreco(linha.Substring(Layout.PreAbe_Inicio, Layout.PreAbe_Tam));
        var precoMaximo = ParsePreco(linha.Substring(Layout.PreMax_Inicio, Layout.PreMax_Tam));
        var precoMinimo = ParsePreco(linha.Substring(Layout.PreMin_Inicio, Layout.PreMin_Tam));
        var precoMedio = ParsePreco(linha.Substring(Layout.PreMed_Inicio, Layout.PreMed_Tam));
        var precoFechamento = ParsePreco(linha.Substring(Layout.PreUlt_Inicio, Layout.PreUlt_Tam));

        // Parse de quantidades
        var numeroNegocios = int.Parse(linha.Substring(Layout.TotNeg_Inicio, Layout.TotNeg_Tam).Trim());
        var quantidadeNegociada = long.Parse(linha.Substring(Layout.QuaTot_Inicio, Layout.QuaTot_Tam).Trim());
        var volumeNegociado = ParsePreco(linha.Substring(Layout.VolTot_Inicio, Layout.VolTot_Tam));

        return Cotacao.Criar(
            dataPregao,
            ticker,
            tipoMercado,
            codigoBdi,
            nomeEmpresa,
            precoAbertura,
            precoMaximo,
            precoMinimo,
            precoMedio,
            precoFechamento,
            quantidadeNegociada,
            volumeNegociado,
            numeroNegocios
        );
    }

    private static DateTime ParseData(string dataStr)
    {
        // Formato AAAAMMDD
        var ano = int.Parse(dataStr.Substring(0, 4));
        var mes = int.Parse(dataStr.Substring(4, 2));
        var dia = int.Parse(dataStr.Substring(6, 2));
        return new DateTime(ano, mes, dia);
    }

    private static TipoMercado ParseTipoMercado(string tipoMercadoStr)
    {
        return tipoMercadoStr switch
        {
            "010" => TipoMercado.Vista,
            "020" => TipoMercado.Fracionario,
            _ => throw new ArgumentException($"Tipo de mercado inválido: {tipoMercadoStr}")
        };
    }

    private static decimal ParsePreco(string precoStr)
    {
        // Preços têm 2 casas decimais implícitas - dividir por 100
        var valorInteiro = long.Parse(precoStr.Trim());
        return valorInteiro / 100m;
    }
}
