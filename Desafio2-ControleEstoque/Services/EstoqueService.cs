using Desafio2_ControleEstoque.Models;

namespace Desafio2_ControleEstoque.Services
{
    public static class EstoqueService
    {
        public static void Movimentar(List<Produto> produtos, int codigo, int qtd, string descricaoMov)
        {
            var produto = produtos.Find(p => p.Codigo == codigo);

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado.");
                return;
            }

            produto.Estoque += qtd;

            Console.WriteLine("\n--- Movimentação Realizada ---");
            Console.WriteLine($"ID: {Guid.NewGuid()}");
            Console.WriteLine($"Descrição: {descricaoMov}");
            Console.WriteLine($"Produto: {produto.Descricao}");
            Console.WriteLine($"Novo estoque: {produto.Estoque}");
            Console.WriteLine("--------------------------------\n");
        }
    }
}
