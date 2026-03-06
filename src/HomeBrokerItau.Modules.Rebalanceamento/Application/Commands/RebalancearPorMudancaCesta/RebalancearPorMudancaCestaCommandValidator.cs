using FluentValidation;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;

public class RebalancearPorMudancaCestaCommandValidator : AbstractValidator<RebalancearPorMudancaCestaCommand>
{
    public RebalancearPorMudancaCestaCommandValidator()
    {
        RuleFor(x => x.CestaAnteriorId)
            .GreaterThan(0).WithMessage("Cesta anterior deve ser informada");

        RuleFor(x => x.CestaNovaId)
            .GreaterThan(0).WithMessage("Nova cesta deve ser informada");

        RuleFor(x => x.CestaNovaId)
            .NotEqual(x => x.CestaAnteriorId).WithMessage("Nova cesta deve ser diferente da anterior");

        RuleFor(x => x.DataRebalanceamento)
            .NotEmpty().WithMessage("Data do rebalanceamento é obrigatória");
    }
}
