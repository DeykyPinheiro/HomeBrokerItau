namespace HomeBrokerItau.Modules.Clientes.Application.DTOs;

public record AdesaoResponseDto(
    long ClienteId,
    string Nome,
    string Cpf,
    string Email,
    decimal ValorAporteMensal,
    string NumeroContaGrafica,
    DateTime DataAdesao,
    string Status
);
