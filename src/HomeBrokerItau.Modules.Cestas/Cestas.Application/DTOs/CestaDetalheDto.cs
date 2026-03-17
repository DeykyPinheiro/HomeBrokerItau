namespace HomeBrokerItau.Modules.Cestas.Application.DTOs;

public record CestaDetalheDto(
    long Id,
    string Nome,
    string Descricao,
    string Status,
    DateTime DataCriacao,
    DateTime? DataDesativacao,
    List<AtivoCestaDto> Ativos
);
