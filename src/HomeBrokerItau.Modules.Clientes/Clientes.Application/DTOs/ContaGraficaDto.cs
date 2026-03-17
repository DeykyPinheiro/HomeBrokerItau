namespace HomeBrokerItau.Modules.Clientes.Application.DTOs;

public record ContaGraficaDto(
    string NumeroConta,
    string Digito,
    DateTime DataAbertura
);
