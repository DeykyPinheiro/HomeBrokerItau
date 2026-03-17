namespace HomeBrokerItau.Modules.Cestas.Domain.Exceptions;

public class CestaNaoEncontradaException : Exception
{
    public CestaNaoEncontradaException(string message) : base(message) { }
}
