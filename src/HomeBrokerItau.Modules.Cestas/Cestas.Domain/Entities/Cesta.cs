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

    public ICollection<AtivoCesta> Ativos { get; private set; } = new List<AtivoCesta>();

    private Cesta() { }

    public bool EstaAtiva => Status == StatusCesta.Ativa;

    public static Result<Cesta> Criar(string nome, string descricao, List<AtivoCestaInput> ativosInput)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(nome))
            erros.Add("Nome da cesta é obrigatório");

        if (ativosInput == null || ativosInput.Count != 5)
            erros.Add("A cesta deve conter exatamente 5 ativos (RN-014)");

        if (ativosInput != null)
        {
            var tickersDistintos = ativosInput.Select(a => a.Ticker.ToUpper()).Distinct().Count();
            if (tickersDistintos != ativosInput.Count)
                erros.Add("Não pode haver tickers duplicados na cesta");

            if (ativosInput.Any(a => a.Percentual <= 0))
                erros.Add("Cada percentual deve ser maior que 0% (RN-016)");

            var somaPercentuais = ativosInput.Sum(a => a.Percentual);
            if (somaPercentuais != 100m)
                erros.Add($"A soma dos percentuais deve ser exatamente 100% (RN-015). Atual: {somaPercentuais}%");

            if (ativosInput.Any(a => a.Ordem < 1 || a.Ordem > 5))
                erros.Add("Ordem deve ser entre 1 e 5");
        }

        if (erros.Any())
            return Result<Cesta>.Failure(erros);

        var cesta = new Cesta
        {
            Nome = nome.Trim(),
            Descricao = descricao?.Trim() ?? string.Empty,
            Status = StatusCesta.Ativa,
            DataCriacao = DateTime.UtcNow
        };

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

        return Result<Cesta>.Success(cesta);
    }

    public void Desativar()
    {
        if (Status == StatusCesta.Desativada)
            throw new CestaJaDesativadaException("Cesta já está desativada");

        Status = StatusCesta.Desativada;
        DataDesativacao = DateTime.UtcNow;
        SetUpdatedAt();
    }
}

public record AtivoCestaInput(string Ticker, decimal Percentual, int Ordem);
