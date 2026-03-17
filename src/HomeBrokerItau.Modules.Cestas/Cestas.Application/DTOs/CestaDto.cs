namespace HomeBrokerItau.Modules.Cestas.Application.DTOs;

public record CestaDto(
    long Id,
    string Nome,
    string Descricao,
    string Status,
    DateTime DataCriacao,
    DateTime? DataDesativacao,
    int QuantidadeAtivos
);
