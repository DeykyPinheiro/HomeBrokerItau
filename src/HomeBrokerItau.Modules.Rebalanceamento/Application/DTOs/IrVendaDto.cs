namespace HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;

public class IrVendaDto
{
    public long ClienteId { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string MesReferencia { get; set; } = string.Empty;
    public decimal TotalVendasMes { get; set; }
    public decimal LucroLiquido { get; set; }
    public decimal Aliquota { get; set; }
    public decimal ValorIR { get; set; }
    public List<IrVendaDetalheDto> Detalhes { get; set; } = new();
}

public class IrVendaDetalheDto
{
    public string Ticker { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal PrecoMedio { get; set; }
    public decimal Lucro { get; set; }
}
