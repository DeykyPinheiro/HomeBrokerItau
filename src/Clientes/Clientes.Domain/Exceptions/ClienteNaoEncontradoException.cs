namespace HomeBrokerItau.Modules.Clientes.Domain.Exceptions;

public class ClienteNaoEncontradoException : Exception
{
    public ClienteNaoEncontradoException(long clienteId)
        : base($"Cliente com ID {clienteId} não encontrado.")
    {
    }

    public ClienteNaoEncontradoException(string cpf)
        : base($"Cliente com CPF {cpf} não encontrado.")
    {
    }
}
