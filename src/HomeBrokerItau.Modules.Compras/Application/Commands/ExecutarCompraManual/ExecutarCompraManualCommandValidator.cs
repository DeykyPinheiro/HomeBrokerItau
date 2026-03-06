using FluentValidation;

namespace HomeBrokerItau.Modules.Compras.Application.Commands.ExecutarCompraManual;

public class ExecutarCompraManualCommandValidator : AbstractValidator<ExecutarCompraManualCommand>
{
    private const int DiasLimiteHistorico = 90;

    public ExecutarCompraManualCommandValidator()
    {
        RuleFor(x => x.DataReferencia)
            .Must(NotBeFutureDate)
            .When(x => x.DataReferencia.HasValue)
            .WithMessage("Data de referência não pode ser futura");

        RuleFor(x => x.DataReferencia)
            .Must(NotBeTooOld)
            .When(x => x.DataReferencia.HasValue)
            .WithMessage($"Data de referência muito antiga. Limite: {DiasLimiteHistorico} dias");
    }

    private static bool NotBeFutureDate(DateTime? data)
    {
        if (!data.HasValue) return true;
        return data.Value.Date <= DateTime.Now.Date;
    }

    private static bool NotBeTooOld(DateTime? data)
    {
        if (!data.HasValue) return true;
        var limite = DateTime.Now.Date.AddDays(-DiasLimiteHistorico);
        return data.Value.Date >= limite;
    }
}
