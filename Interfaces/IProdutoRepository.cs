using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IProdutoRepository
{
    void Cadastrar(Produto novoProduto);
    void Deletar(Produto produto);
    Produto BuscarPorId(int id);
    List<Produto> Listar(Produto produto);
    void Atualizar (Produto listaProduto);
}
