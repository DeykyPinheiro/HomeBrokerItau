using FluentValidation;
using HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;

namespace HomeBrokerItau.Modules.Cestas.Application.Validators;

public class CadastrarCestaCommandValidator : AbstractValidator<CadastrarCestaCommand>
{
    public CadastrarCestaCommandValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome da cesta é obrigatório")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Descricao)
            .MaximumLength(500).WithMessage("Descrição deve ter no máximo 500 caracteres");

        RuleFor(x => x.Ativos)
            .NotNull().WithMessage("Lista de ativos é obrigatória")
            .Must(x => x.Count == 5).WithMessage("A cesta deve conter exatamente 5 ativos (RN-014)");

        RuleForEach(x => x.Ativos).ChildRules(ativo =>
        {
            ativo.RuleFor(x => x.Ticker)
                .NotEmpty().WithMessage("Ticker é obrigatório")
                .MaximumLength(10).WithMessage("Ticker deve ter no máximo 10 caracteres");

            ativo.RuleFor(x => x.Percentual)
                .GreaterThan(0).WithMessage("Percentual deve ser maior que 0 (RN-016)")
                .LessThanOrEqualTo(100).WithMessage("Percentual não pode ser maior que 100");

            ativo.RuleFor(x => x.Ordem)
                .InclusiveBetween(1, 5).WithMessage("Ordem deve ser entre 1 e 5");
        });

        RuleFor(x => x.Ativos)
            .Must(x => x.Sum(a => a.Percentual) == 100)
            .WithMessage("A soma dos percentuais deve ser exatamente 100% (RN-015)")
            .When(x => x.Ativos != null && x.Ativos.Count == 5);

        RuleFor(x => x.Ativos)
            .Must(x => x.Select(a => a.Ticker.ToUpper()).Distinct().Count() == x.Count)
            .WithMessage("Não pode haver tickers duplicados na cesta")
            .When(x => x.Ativos != null);
    }
}