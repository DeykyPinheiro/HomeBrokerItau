using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Cestas.Domain.Entities;

public class AtivoCesta : Entity
{
    public long CestaId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;  // Ex: PETR4, VALE3
    public decimal PercentualAlocacao { get; private set; }
    public int Ordem { get; private set; }  // Ordem de exibição 1-5

    public Cesta Cesta { get; private set; } = null!;

    private AtivoCesta() { }

    public static Result<AtivoCesta> Criar(string ticker, decimal percentual, int ordem)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(ticker))
            erros.Add("Ticker é obrigatório");

        if (ticker.Length > 10)
            erros.Add("Ticker deve ter no máximo 10 caracteres");

        if (percentual <= 0)
            erros.Add("Percentual deve ser maior que 0 (RN-016)");

        if (percentual > 100)
            erros.Add("Percentual não pode ser maior que 100");

        if (ordem < 1 || ordem > 5)
            erros.Add("Ordem deve ser entre 1 e 5");

        if (erros.Any())
            return BuildingBlocks.Application.Result<AtivoCesta>.Failure(erros);

        var ativo = new AtivoCesta
        {
            Ticker = ticker.ToUpper().Trim(),
            PercentualAlocacao = percentual,
            Ordem = ordem
        };

        return BuildingBlocks.Application.Result<AtivoCesta>.Success(ativo);
    }
}
