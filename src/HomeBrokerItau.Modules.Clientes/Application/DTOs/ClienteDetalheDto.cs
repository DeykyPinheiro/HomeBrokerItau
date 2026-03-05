namespace HomeBrokerItau.Modules.Clientes.Application.DTOs;

public record ClienteDetalheDto(
    long Id,
    string Nome,
    string Cpf,
    string Email,
    decimal ValorAporteMensal,
    string Status,
    DateTime DataAdesao,
    DateTime? DataCancelamento,
    ContaGraficaDto? ContaGrafica,
    CustodiaResumoDto? Custodia
);
