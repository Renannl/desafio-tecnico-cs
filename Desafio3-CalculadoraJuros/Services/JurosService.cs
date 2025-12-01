using System;

namespace Desafio3_CalculadoraJuros.Services
{
    public static class JurosService
    {
        public static (double juros, double total) CalcularJuros(double valor, string vencimento)
        {
            DateTime dataVenc = DateTime.ParseExact(vencimento, "dd/MM/yyyy", null);
            DateTime hoje = DateTime.Today;

            int diasAtraso = (hoje - dataVenc).Days;

            if (diasAtraso <= 0)
                return (0, valor);

            double juros = valor * 0.025 * diasAtraso;
            return (juros, valor + juros);
        }
    }
}
