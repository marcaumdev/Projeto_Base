using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        void Cadastrar(Produto produto);

        void Listar(Guid id, Produto produtoAtualizado);

        void Deletar(Guid id);
        List<Produto> ListarProduto();
    }
}
