namespace HomeBrokerItau.Modules.Clientes.Domain.Exceptions;

public class CPFJaCadastradoException : Exception
{
    public CPFJaCadastradoException(string cpf)
        : base($"CPF {cpf} já está cadastrado no sistema.")
    {
    }
}
