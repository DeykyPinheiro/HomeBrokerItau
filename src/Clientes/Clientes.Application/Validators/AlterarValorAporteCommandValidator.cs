using FluentValidation;
using HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;

namespace HomeBrokerItau.Modules.Clientes.Application.Validators;

public class AlterarValorAporteCommandValidator : AbstractValidator<AlterarValorAporteCommand>
{
    public AlterarValorAporteCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("ID do cliente deve ser maior que zero");

        RuleFor(x => x.NovoValorAporte)
            .GreaterThanOrEqualTo(100).WithMessage("Valor mínimo de aporte é R$ 100,00");
    }
}
