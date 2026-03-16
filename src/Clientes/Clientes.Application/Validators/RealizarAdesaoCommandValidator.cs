using FluentValidation;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;

namespace HomeBrokerItau.Modules.Clientes.Application.Validators;

public class RealizarAdesaoCommandValidator : AbstractValidator<RealizarAdesaoCommand>
{
    public RealizarAdesaoCommandValidator()
    {
        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Must(BeValidCpf).WithMessage("CPF inválido");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório")
            .EmailAddress().WithMessage("Email inválido");

        RuleFor(x => x.ValorAporteMensal)
            .GreaterThanOrEqualTo(100).WithMessage("Valor mínimo de aporte é R$ 100,00");
    }

    private static bool BeValidCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        var cpfLimpo = cpf.Replace(".", "").Replace("-", "");
        if (cpfLimpo.Length != 11)
            return false;
        if (!cpfLimpo.All(char.IsDigit))
            return false;
        if (cpfLimpo.Distinct().Count() == 1)
            return false;

        return true;
    }
}
