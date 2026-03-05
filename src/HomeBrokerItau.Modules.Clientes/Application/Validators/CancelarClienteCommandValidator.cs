using FluentValidation;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;

namespace HomeBrokerItau.Modules.Clientes.Application.Validators;

public class CancelarClienteCommandValidator : AbstractValidator<CancelarClienteCommand>
{
    public CancelarClienteCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("ID do cliente deve ser maior que zero");
    }
}
