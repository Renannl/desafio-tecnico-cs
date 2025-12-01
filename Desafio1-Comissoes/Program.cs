using Desafio1_Comissoes.Services;

class Program
{
    static void Main()
    {
        var servico = new VendasService();
        var comissoes = servico.CalcularComissoes();

        foreach (var c in comissoes)
            Console.WriteLine($"{c.Key}: R$ {c.Value:F2}");
    }
}
