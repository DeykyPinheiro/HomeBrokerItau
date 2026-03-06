using Bogus;
using HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;

namespace HomeBrokerItau.UnitTests.TestHelpers;

public static class FixtureFactory
{
    private static readonly Faker Faker = new("pt_BR");

    public static Cliente CriarClienteValido()
    {
        var resultado = Cliente.Criar(
            GerarCpfValido(),
            Faker.Name.FullName(),
            Faker.Internet.Email(),
            Faker.Random.Decimal(100, 10000)
        );

        return resultado.Value!;
    }

    public static HomeBrokerItau.Modules.Cestas.Domain.Entities.Cesta CriarCestaValida()
    {
        var ativosInput = new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };

        var resultado = HomeBrokerItau.Modules.Cestas.Domain.Entities.Cesta.Criar(
            "Top Five Itaú",
            "Cesta de recomendação diversificada",
            ativosInput
        );

        return resultado.Value!;
    }

    public static HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCesta CriarAtivoCestaValido()
    {
        var resultado = HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCesta.Criar("PETR4", 20m, 1);
        return resultado.Value!;
    }

    public static CadastrarCestaCommand CriarCadastrarCestaCommandValido()
    {
        return new CadastrarCestaCommand(
            "Top Five Itaú",
            "Cesta de recomendação diversificada",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );
    }

    public static RealizarAdesaoCommand CriarRealizarAdesaoCommandValido()
    {
        return new RealizarAdesaoCommand(
            GerarCpfValido(),
            Faker.Name.FullName(),
            Faker.Internet.Email(),
            Faker.Random.Decimal(100, 10000)
        );
    }

    public static string GerarCpfValido()
    {
        // CPF válido para testes: 529.982.247-25
        return "52998224725";
    }

    public static string GerarCpfFormatado()
    {
        return "529.982.247-25";
    }

    public static string GerarEmailValido()
    {
        return Faker.Internet.Email();
    }

    public static decimal GerarValorAporteValido()
    {
        return Faker.Random.Decimal(100, 10000);
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaValidos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComSoma90()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 15m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 15m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComSoma110()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 25m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComPercentualZero()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 0m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 25m, 3),
            new("BBDC4", 25m, 4),
            new("WEGE3", 25m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComTickersDuplicados()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("PETR4", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaCom4Ativos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 25m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 25m, 3),
            new("BBDC4", 25m, 4)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaCom6Ativos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 10m, 5),
            new("ABEV3", 10m, 6)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComPercentuaisDecimais()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("PETR4", 20.5m, 1),
            new("VALE3", 19.5m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput> CriarAtivosCestaComOrdemDiferente()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput>
        {
            new("WEGE3", 20m, 5),
            new("BBDC4", 20m, 4),
            new("ITUB4", 20m, 3),
            new("VALE3", 20m, 2),
            new("PETR4", 20m, 1)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainValidos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComSoma90()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 15m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 15m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComSoma110()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 25m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainCom4Ativos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 25m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 25m, 3),
            new("BBDC4", 25m, 4)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainCom6Ativos()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 10m, 5),
            new("ABEV3", 10m, 6)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComPercentualZero()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 0m, 1),
            new("VALE3", 25m, 2),
            new("ITUB4", 25m, 3),
            new("BBDC4", 25m, 4),
            new("WEGE3", 25m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComTickersDuplicados()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("PETR4", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComPercentuaisDecimais()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("PETR4", 20.5m, 1),
            new("VALE3", 19.5m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };
    }

    public static List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput> CriarAtivosCestaDomainComOrdemDiferente()
    {
        return new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("WEGE3", 20m, 5),
            new("BBDC4", 20m, 4),
            new("ITUB4", 20m, 3),
            new("VALE3", 20m, 2),
            new("PETR4", 20m, 1)
        };
    }
}