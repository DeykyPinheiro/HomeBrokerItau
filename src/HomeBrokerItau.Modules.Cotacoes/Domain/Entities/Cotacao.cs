using HomeBrokerItau.Modules.Cotacoes.Domain.Enums;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Cotacoes.Domain.Entities;

public class Cotacao : Entity
{
    public DateTime DataPregao { get; private set; }
    public string Ticker { get; private set; } = string.Empty;           // CODNEG trim
    public TipoMercado TipoMercado { get; private set; } // TPMERC: 010=Vista, 020=Fracionario
    public string CodigoBdi { get; private set; } = string.Empty;        // CODBDI: 02=LotePadrao, 96=Fracionario
    public string NomeEmpresa { get; private set; } = string.Empty;      // NOMRES trim
    public decimal PrecoAbertura { get; private set; }   // PREABE / 100
    public decimal PrecoMaximo { get; private set; }     // PREMAX / 100
    public decimal PrecoMinimo { get; private set; }     // PREMIN / 100
    public decimal PrecoMedio { get; private set; }      // PREMED / 100
    public decimal PrecoFechamento { get; private set; } // PREULT / 100
    public long QuantidadeNegociada { get; private set; } // QUATOT
    public decimal VolumeNegociado { get; private set; } // VOLTOT / 100
    public int NumeroNegocios { get; private set; }      // TOTNEG

    private Cotacao() { }

    public Cotacao(
        DateTime dataPregao,
        string ticker,
        TipoMercado tipoMercado,
        string codigoBdi,
        string nomeEmpresa,
        decimal precoAbertura,
        decimal precoMaximo,
        decimal precoMinimo,
        decimal precoMedio,
        decimal precoFechamento,
        long quantidadeNegociada,
        decimal volumeNegociado,
        int numeroNegocios)
    {
        DataPregao = dataPregao;
        Ticker = ticker;
        TipoMercado = tipoMercado;
        CodigoBdi = codigoBdi;
        NomeEmpresa = nomeEmpresa;
        PrecoAbertura = precoAbertura;
        PrecoMaximo = precoMaximo;
        PrecoMinimo = precoMinimo;
        PrecoMedio = precoMedio;
        PrecoFechamento = precoFechamento;
        QuantidadeNegociada = quantidadeNegociada;
        VolumeNegociado = volumeNegociado;
        NumeroNegocios = numeroNegocios;
    }

    // Factory method para criação a partir da linha parseada
    public static Cotacao Criar(
        DateTime dataPregao,
        string ticker,
        TipoMercado tipoMercado,
        string codigoBdi,
        string nomeEmpresa,
        decimal precoAbertura,
        decimal precoMaximo,
        decimal precoMinimo,
        decimal precoMedio,
        decimal precoFechamento,
        long quantidadeNegociada,
        decimal volumeNegociado,
        int numeroNegocios)
    {
        return new Cotacao(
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
            numeroNegocios);
    }
}
