namespace HomeBrokerItau.Modules.Clientes.Domain.Exceptions;

public class ValorAporteInvalidoException : Exception
{
    public ValorAporteInvalidoException(string message)
        : base(message)
    {
    }
}
