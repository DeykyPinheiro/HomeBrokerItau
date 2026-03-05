namespace HomeBrokerItau.Modules.Clientes.Domain.Exceptions;

public class ClienteNaoEncontradoException : Exception
{
    public ClienteNaoEncontradoException(long clienteId)
        : base($"Cliente com ID {clienteId} n\u00e3o encontrado.")
    {
    }

    public ClienteNaoEncontradoException(string cpf)
        : base($"Cliente com CPF {cpf} n\u00e3o encontrado.")
    {
    }
}
