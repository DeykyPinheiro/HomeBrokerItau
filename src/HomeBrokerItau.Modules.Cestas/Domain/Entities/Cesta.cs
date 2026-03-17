using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.Modules.Cestas.Domain.Events;
using HomeBrokerItau.Modules.Cestas.Domain.Exceptions;

namespace HomeBrokerItau.Modules.Cestas.Domain.Entities;

public class Cesta : Entity, IAggregateRoot
{
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public StatusCesta Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataDesativacao { get; private set; }

    // Navegação
    public ICollection<AtivoCesta> Ativos { get; private set; } = new List<AtivoCesta>();

    private Cesta() { }

    public bool EstaAtiva => Status == StatusCesta.Ativa;

    // Factory method para criar nova cesta ativa
    public static BuildingBlocks.Application.Result<Cesta> Criar(string nome, string descricao, List<AtivoCestaInput> ativosInput)
    {
        var erros = new List<string>();

        // Validações básicas
        if (string.IsNullOrWhiteSpace(nome))
            erros.Add("Nome da cesta é obrigatório");

        // RN-014: A cesta deve conter exatamente 5 ações
        if (ativosInput == null || ativosInput.Count != 5)
            erros.Add("A cesta deve conter exatamente 5 ativos (RN-014)");

        if (ativosInput != null)
        {
            // Verificar tickers duplicados
            var tickersDistintos = ativosInput.Select(a => a.Ticker.ToUpper()).Distinct().Count();
            if (tickersDistintos != ativosInput.Count)
                erros.Add("Não pode haver tickers duplicados na cesta");

            // RN-016: Cada percentual deve ser maior que 0%
            if (ativosInput.Any(a => a.Percentual <= 0))
                erros.Add("Cada percentual deve ser maior que 0% (RN-016)");

            // RN-015: A soma dos percentuais deve ser exatamente 100%
            var somaPercentuais = ativosInput.Sum(a => a.Percentual);
            if (somaPercentuais != 100m)
                erros.Add($"A soma dos percentuais deve ser exatamente 100% (RN-015). Atual: {somaPercentuais}%");

            // Validar ordens
            if (ativosInput.Any(a => a.Ordem < 1 || a.Ordem > 5))
                erros.Add("Ordem deve ser entre 1 e 5");
        }

        if (erros.Any())
            return BuildingBlocks.Application.Result<Cesta>.Failure(erros);

        var cesta = new Cesta
        {
            Nome = nome.Trim(),
            Descricao = descricao?.Trim() ?? string.Empty,
            Status = StatusCesta.Ativa,
            DataCriacao = DateTime.UtcNow
        };

        // Criar ativos da cesta
        if (ativosInput != null)
        {
            foreach (var input in ativosInput.OrderBy(a => a.Ordem))
            {
                var ativo = AtivoCesta.Criar(input.Ticker, input.Percentual, input.Ordem);
                if (ativo.IsSuccess)
                {
                    cesta.Ativos.Add(ativo.Value!);
                }
            }
        }

        return BuildingBlocks.Application.Result<Cesta>.Success(cesta);
    }

    // RN-017: Desativar cesta atual
    public void Desativar()
    {
        if (Status == StatusCesta.Desativada)
            throw new CestaJaDesativadaException("Cesta já está desativada");

        Status = StatusCesta.Desativada;
        DataDesativacao = DateTime.UtcNow;
        SetUpdatedAt();
    }
}

// Input para criação de ativo na cesta
public record AtivoCestaInput(
    string Ticker,
    decimal Percentual,
    int Ordem
);
