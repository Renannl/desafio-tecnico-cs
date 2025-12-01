using Desafio2_ControleEstoque.Models;
using Desafio2_ControleEstoque.Services;

class Program
{
    static void Main()
    {
        var produtos = ObterProdutos();

        EstoqueService.Movimentar(produtos, 101, +50, "Reposição de estoque");
        EstoqueService.Movimentar(produtos, 103, -30, "Venda no balcão");
    }

    static List<Produto> ObterProdutos()
    {
        return new List<Produto>
        {
            new Produto(101, "Caneta Azul", 150),
            new Produto(102, "Caderno Universitário", 75),
            new Produto(103, "Borracha Branca", 200),
            new Produto(104, "Lápis Preto HB", 320),
            new Produto(105, "Marcador de Texto Amarelo", 90)
        };
    }
}
