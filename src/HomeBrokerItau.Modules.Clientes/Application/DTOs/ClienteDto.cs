namespace HomeBrokerItau.Modules.Clientes.Application.DTOs;

public record ClienteDto(
    long Id,
    string Nome,
    string Cpf,
    string Email,
    decimal ValorAporteMensal,
    string Status,
    DateTime DataAdesao
);
