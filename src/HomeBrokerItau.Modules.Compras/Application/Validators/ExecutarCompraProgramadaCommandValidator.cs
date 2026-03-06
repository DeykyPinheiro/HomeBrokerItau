using FluentValidation;
using HomeBrokerItau.Modules.Compras.Application.Commands;

namespace HomeBrokerItau.Modules.Compras.Application.Validators;

public class ExecutarCompraProgramadaCommandValidator : AbstractValidator<ExecutarCompraProgramadaCommand>
{
    public ExecutarCompraProgramadaCommandValidator()
    {
        RuleFor(x => x.DataReferencia)
            .NotEmpty().WithMessage("Data de referência é obrigatória")
            .Must(BeValidBusinessDate).WithMessage("Data de referência deve ser um dia útil (segunda a sexta-feira)");

        RuleFor(x => x.CorrelationId)
            .NotEmpty().WithMessage("CorrelationId é obrigatório");
    }

    private bool BeValidBusinessDate(DateTime data)
    {
        // Verificar se é dia útil (segunda a sexta-feira)
        return data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday;
    }
}
