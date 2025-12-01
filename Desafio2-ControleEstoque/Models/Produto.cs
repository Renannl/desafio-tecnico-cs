namespace Desafio2_ControleEstoque.Models
{
    public class Produto
    {
        public int Codigo { get; }
        public string Descricao { get; }
        public int Estoque { get; set; }

        public Produto(int codigo, string descricao, int estoque)
        {
            Codigo = codigo;
            Descricao = descricao;
            Estoque = estoque;
        }
    }
}
