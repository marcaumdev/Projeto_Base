using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        public void buscarIdproduto(int id);

        public void InserirProduto(Produto produto);

        public void AtualizarProduto(int id, Produto produto);

        public void DeletarProduto(int id);

        List<Produto> listarProdutos();
    }
}
