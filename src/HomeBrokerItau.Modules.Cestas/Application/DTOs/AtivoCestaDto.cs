namespace HomeBrokerItau.Modules.Cestas.Application.DTOs;

public record AtivoCestaDto(
    string Ticker,
    decimal Percentual,
    int Ordem
);