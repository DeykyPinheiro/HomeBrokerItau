using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Cestas.Domain.Entities;

public class Cesta : Entity
{
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataAtivacao { get; private set; }
    public DateTime? DataInativacao { get; private set; }
    public StatusCesta Status { get; private set; }
    public ICollection<AtivoCesta> Ativos { get; private set; } = new List<AtivoCesta>();

    private Cesta() { }

    public Cesta(string nome, string descricao)
    {
        Nome = nome;
        Descricao = descricao;
        DataCriacao = DateTime.UtcNow;
        Status = StatusCesta.Rascunho;
    }

    public void Ativar()
    {
        Status = StatusCesta.Ativa;
        DataAtivacao = DateTime.UtcNow;
        DataInativacao = null;
        SetUpdatedAt();
    }

    public void Inativar()
    {
        Status = StatusCesta.Inativa;
        DataInativacao = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void AdicionarAtivo(AtivoCesta ativo)
    {
        Ativos.Add(ativo);
        SetUpdatedAt();
    }
}
