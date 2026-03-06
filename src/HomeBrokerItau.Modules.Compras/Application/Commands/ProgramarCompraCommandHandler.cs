using MediatR;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ProgramarCompraCommandHandler : IRequestHandler<ProgramarCompraCommand, Result<Guid>>
{
    private readonly ICompraProgramadaRepository _compraRepository;
    private readonly ILogger<ProgramarCompraCommandHandler> _logger;

    public ProgramarCompraCommandHandler(
        ICompraProgramadaRepository compraRepository,
        ILogger<ProgramarCompraCommandHandler> logger)
    {
        _compraRepository = compraRepository;
        _logger = logger;
    }

    public async Task<Result<Guid>> Handle(ProgramarCompraCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Programando compra para cliente {ClienteId}, cesta {CestaId}, valor {ValorAporte}",
            request.ClienteId, request.CestaId, request.ValorAporte);

        // RN-003: Valor mínimo de aporte é R$ 100,00
        if (request.ValorAporte < 100)
        {
            return Result<Guid>.Failure(new[] { "Valor mínimo de aporte é R$ 100,00" });
        }

        var dataProgramada = CalcularProximaDataExecucao();

        var compraProgramada = new CompraProgramada(
            request.ClienteId,
            request.CestaId,
            request.ValorAporte,
            dataProgramada);

        await _compraRepository.AdicionarAsync(compraProgramada, cancellationToken);

        _logger.LogInformation(
            "Compra programada criada com sucesso. Id: {CompraId}, Data: {DataProgramada}",
            compraProgramada.Id, dataProgramada);

        return Result<Guid>.Success(Guid.NewGuid());
    }

    private static DateTime CalcularProximaDataExecucao()
    {
        var hoje = DateTime.Now.Date;
        var diasExecucao = new[] { 5, 15, 25 };

        foreach (var dia in diasExecucao)
        {
            var dataCandidata = new DateTime(hoje.Year, hoje.Month, dia);
            if (dataCandidata >= hoje)
                return dataCandidata;
        }

        return new DateTime(hoje.Year, hoje.Month + 1, 5);
    }
}

public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public IEnumerable<string> Errors { get; }

    private Result(bool isSuccess, T? value, IEnumerable<string> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(true, value, Array.Empty<string>());
    public static Result<T> Failure(IEnumerable<string> errors) => new(false, default, errors);
}
