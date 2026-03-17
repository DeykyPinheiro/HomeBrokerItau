namespace HomeBrokerItau.Modules.Cestas.Application.DTOs;

public record CadastrarCestaResponseDto(
    long CestaId,
    string Nome,
    string Status,
    DateTime DataCriacao,
    List<AtivoCestaDto> Ativos
);
