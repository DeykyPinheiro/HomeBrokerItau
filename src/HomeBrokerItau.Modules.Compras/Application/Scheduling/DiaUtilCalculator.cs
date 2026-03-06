namespace HomeBrokerItau.Modules.Compras.Application.Scheduling;

public interface IDiaUtilCalculator
{
    DateTime ObterDiaUtilAnterior(DateTime data);
    bool EhDiaUtil(DateTime data);
    DateTime CalcularProximaDataExecucao(int diaBase, DateTime? referencia = null);
}

public class DiaUtilCalculator : IDiaUtilCalculator
{
    private static readonly HashSet<DateTime> FeriadosFixos = new();

    public DiaUtilCalculator()
    {
        InicializarFeriados(DateTime.Now.Year);
    }

    private void InicializarFeriados(int ano)
    {
        FeriadosFixos.Clear();

        FeriadosFixos.Add(new DateTime(ano, 1, 1));   // Ano Novo
        FeriadosFixos.Add(new DateTime(ano, 4, 21));  // Tiradentes
        FeriadosFixos.Add(new DateTime(ano, 5, 1));   // Dia do Trabalho
        FeriadosFixos.Add(new DateTime(ano, 9, 7));   // Independência
        FeriadosFixos.Add(new DateTime(ano, 10, 12)); // Nossa Senhora Aparecida
        FeriadosFixos.Add(new DateTime(ano, 11, 2));  // Finados
        FeriadosFixos.Add(new DateTime(ano, 11, 15)); // Proclamação da República
        FeriadosFixos.Add(new DateTime(ano, 12, 25)); // Natal

        var pascoa = CalcularPascoa(ano);
        FeriadosFixos.Add(pascoa);                          // Páscoa (domingo)
        FeriadosFixos.Add(pascoa.AddDays(-2));              // Sexta-feira Santa
        FeriadosFixos.Add(pascoa.AddDays(-47));             // Carnaval (terça)
        FeriadosFixos.Add(pascoa.AddDays(-48));             // Carnaval (segunda)
        FeriadosFixos.Add(pascoa.AddDays(60));              // Corpus Christi
    }

    private static DateTime CalcularPascoa(int ano)
    {
        int a = ano % 19;
        int b = ano / 100;
        int c = ano % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int mes = (h + l - 7 * m + 114) / 31;
        int dia = ((h + l - 7 * m + 114) % 31) + 1;

        return new DateTime(ano, mes, dia);
    }

    public bool EhDiaUtil(DateTime data)
    {
        var dataSemHora = data.Date;

        if (dataSemHora.DayOfWeek == DayOfWeek.Saturday || dataSemHora.DayOfWeek == DayOfWeek.Sunday)
            return false;

        if (FeriadosFixos.Contains(dataSemHora))
            return false;

        return true;
    }

    public DateTime ObterDiaUtilAnterior(DateTime data)
    {
        var dataAtual = data.Date;

        do
        {
            dataAtual = dataAtual.AddDays(-1);
        } while (!EhDiaUtil(dataAtual));

        return dataAtual;
    }

    public DateTime CalcularProximaDataExecucao(int diaBase, DateTime? referencia = null)
    {
        var dataRef = referencia?.Date ?? DateTime.Now.Date;
        var anoAtual = dataRef.Year;
        var mesAtual = dataRef.Month;

        InicializarFeriados(anoAtual);

        var dataCandidata = new DateTime(anoAtual, mesAtual, diaBase);

        if (dataCandidata < dataRef)
        {
            mesAtual++;
            if (mesAtual > 12)
            {
                mesAtual = 1;
                anoAtual++;
                InicializarFeriados(anoAtual);
            }
            dataCandidata = new DateTime(anoAtual, mesAtual, diaBase);
        }

        while (!EhDiaUtil(dataCandidata))
        {
            dataCandidata = dataCandidata.AddDays(1);
        }

        return dataCandidata;
    }
}
