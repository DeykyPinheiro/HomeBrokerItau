using FluentValidation;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorDesvioProporcao;

public class RebalancearPorDesvioProporcaoCommandValidator : AbstractValidator<RebalancearPorDesvioProporcaoCommand>
{
    public RebalancearPorDesvioProporcaoCommandValidator()
    {
        RuleFor(x => x.LimiarDesvioPercentual)
            .GreaterThan(0)
            .WithMessage("Limiar de desvio deve ser maior que zero")
            .LessThanOrEqualTo(100)
            .WithMessage("Limiar de desvio deve ser no máximo 100%");

        RuleFor(x => x.DataReferencia)
            .NotEmpty()
            .WithMessage("Data de referência é obrigatória");
    }
}
