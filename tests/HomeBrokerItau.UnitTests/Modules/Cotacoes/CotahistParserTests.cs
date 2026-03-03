using HomeBrokerItau.Modules.Cotacoes.Application.Services;
using HomeBrokerItau.Modules.Cotacoes.Domain.Enums;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cotacoes;

public class CotahistParserTests
{
    private readonly CotahistParser _parser;

    public CotahistParserTests()
    {
        _parser = new CotahistParser();
    }

    private string CriarLinhaCotahist(
        string tipReg = "01",
        string datPre = "20260225",
        string codBdi = "02",
        string codNeg = "PETR4",
        string tpMerc = "010",
        string nomRes = "PETROBRAS",
        string preAbe = "0000000003520",
        string preMax = "0000000003650",
        string preMin = "0000000003480",
        string preMed = "0000000003560",
        string preUlt = "0000000003580",
        string totNeg = "03456",
        string quaTot = "0000000000015000",
        string volTot = "000000000000537600")
    {
        // Layout COTAHIST - 245 caracteres
        // TIPREG(2) + DATPRE(8) + CODBDI(2) + CODNEG(12) + TPMERC(3) + NOMRES(12) + ESPECI(10) + PRAZOT(3) + MODREF(4)
        // + PREABE(13) + PREMAX(13) + PREMIN(13) + PREMED(13) + PREULT(13) + PREOFC(13) + PREOFV(13) + TOTNEG(5)
        // + QUATOT(18) + VOLTOT(18) + PREEXE(13) + INDOPC(1) + DATVEN(8) + FATCOT(7) + PTOEXE(13) + CODISI(12) + DISMES(3)

        var linha = tipReg;                                      // 0-1 (2)
        linha += datPre;                                         // 2-9 (8)
        linha += codBdi;                                         // 10-11 (2)
        linha += codNeg.PadRight(12);                            // 12-23 (12)
        linha += tpMerc;                                         // 24-26 (3)
        linha += nomRes.PadRight(12);                            // 27-38 (12)
        linha += "PN      N1";                                   // 39-48 (10) - ESPECI
        linha += "   ";                                          // 49-51 (3) - PRAZOT
        linha += "R$  ";                                         // 52-55 (4) - MODREF
        linha += preAbe;                                         // 56-68 (13)
        linha += preMax;                                         // 69-81 (13)
        linha += preMin;                                         // 82-94 (13)
        linha += preMed;                                         // 95-107 (13)
        linha += preUlt;                                         // 108-120 (13)
        linha += preUlt;                                         // 121-133 (13) - PREOFC
        linha += preUlt;                                         // 134-146 (13) - PREOFV
        linha += totNeg.PadLeft(5, '0');                         // 147-151 (5)
        linha += quaTot.PadLeft(18, '0');                        // 152-169 (18)
        linha += volTot.PadLeft(18, '0');                        // 170-187 (18)
        linha += "0000000000000";                                // 188-200 (13) - PREEXE
        linha += "0";                                            // 201 (1) - INDOPC
        linha += "00000000";                                     // 202-209 (8) - DATVEN
        linha += "0000000";                                      // 210-216 (7) - FATCOT
        linha += "0000000000000";                                // 217-229 (13) - PTOEXE
        linha += "BRPETRACNPR6";                                 // 230-241 (12) - CODISI
        linha += "180";                                          // 242-244 (3) - DISMES

        return linha;
    }

    [Fact]
    public void ParseLinha_LinhaValidaVista_RetornaCotacaoComValoresCorretos()
    {
        // Arrange
        var linha = CriarLinhaCotahist();

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.NotNull(cotacao);
        Assert.Equal(new DateTime(2026, 2, 25), cotacao.DataPregao);
        Assert.Equal("PETR4", cotacao.Ticker);
        Assert.Equal(TipoMercado.Vista, cotacao.TipoMercado);
        Assert.Equal("02", cotacao.CodigoBdi);
        Assert.Equal("PETROBRAS", cotacao.NomeEmpresa);
        Assert.Equal(35.20m, cotacao.PrecoAbertura);
        Assert.Equal(36.50m, cotacao.PrecoMaximo);
        Assert.Equal(34.80m, cotacao.PrecoMinimo);
        Assert.Equal(35.60m, cotacao.PrecoMedio);
        Assert.Equal(35.80m, cotacao.PrecoFechamento);
        Assert.Equal(15000L, cotacao.QuantidadeNegociada);
        Assert.Equal(5376.00m, cotacao.VolumeNegociado);
        Assert.Equal(3456, cotacao.NumeroNegocios);
    }

    [Fact]
    public void ParseLinha_LinhaValidaFracionario_RetornaCotacaoComValoresCorretos()
    {
        // Arrange - TPMERC=020 (Fracionario) e CODBDI=96
        var linha = CriarLinhaCotahist(
            codBdi: "96",
            codNeg: "PETR4F",
            tpMerc: "020",
            preUlt: "0000000003880");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.NotNull(cotacao);
        Assert.Equal(new DateTime(2026, 2, 25), cotacao.DataPregao);
        Assert.Equal("PETR4F", cotacao.Ticker);
        Assert.Equal(TipoMercado.Fracionario, cotacao.TipoMercado);
        Assert.Equal("96", cotacao.CodigoBdi);
    }

    [Fact]
    public void ParseLinha_TipRegDiferenteDe01_RetornaNull()
    {
        // Arrange - Header (TIPREG=00)
        var linha = CriarLinhaCotahist(tipReg: "00");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_TpMerc070Opcao_RetornaNull()
    {
        // Arrange - TPMERC=070 (Opcao de compra) - deve ser ignorada
        var linha = CriarLinhaCotahist(tpMerc: "070");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_CodBdi12FII_RetornaNull()
    {
        // Arrange - CODBDI=12 (Fundo Imobiliario) - deve ser ignorada
        var linha = CriarLinhaCotahist(codBdi: "12", codNeg: "HGLG11      ", nomRes: "CSHG LOGIST ");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_TpMerc030Termo_RetornaNull()
    {
        // Arrange - TPMERC=030 (Termo) - deve ser ignorada
        var linha = CriarLinhaCotahist(tpMerc: "030");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_PrecoComConversaoCorreta_RetornaValorDecimalCorreto()
    {
        // Arrange - Teste especifico para conversao de preco /100
        // PREULT = 0000000003850 -> R$ 38,50
        var linha = CriarLinhaCotahist(
            codNeg: "VALE3       ",
            nomRes: "VALE        ",
            preAbe: "0000000003860",
            preMax: "0000000003890",
            preMin: "0000000003800",
            preMed: "0000000003870",
            preUlt: "0000000003850");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.NotNull(cotacao);
        Assert.Equal(38.50m, cotacao.PrecoFechamento);
        Assert.Equal(38.70m, cotacao.PrecoMedio);
        Assert.Equal(38.90m, cotacao.PrecoMaximo);
        Assert.Equal(38.00m, cotacao.PrecoMinimo);
        Assert.Equal(38.60m, cotacao.PrecoAbertura);
    }

    [Fact]
    public void ParseLinha_LinhaComTamanhoIncorreto_RetornaNull()
    {
        // Arrange - Linha curta demais
        var linhaCurta = "012026022502PETR4";

        // Act
        var cotacao = _parser.ParseLinha(linhaCurta);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_TrailerComTipReg99_RetornaNull()
    {
        // Arrange - Trailer (TIPREG=99)
        var linha = CriarLinhaCotahist(tipReg: "99");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.Null(cotacao);
    }

    [Fact]
    public void ParseLinha_PrecoExemploDocumentacao_3850Retorna38reais50()
    {
        // Arrange - Exemplo da documentacao: 0000000003850 => R$ 38,50
        var linha = CriarLinhaCotahist(preUlt: "0000000003850");

        // Act
        var cotacao = _parser.ParseLinha(linha);

        // Assert
        Assert.NotNull(cotacao);
        Assert.Equal(38.50m, cotacao.PrecoFechamento);
    }
}