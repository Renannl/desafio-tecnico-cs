using Desafio3_CalculadoraJuros.Services;

class Program
{
    static void Main()
    {
        double valor = 1000;
        string vencimento = "01/11/2025";

        var (juros, total) = JurosService.CalcularJuros(valor, vencimento);

        Console.WriteLine($"Juros: R$ {juros:F2}");
        Console.WriteLine($"Total a pagar: R$ {total:F2}");
    }
}
