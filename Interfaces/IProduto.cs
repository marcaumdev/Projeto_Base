using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IProduto
{
    public void Listar(Produto produto);

    public void Inserir(Produto produto);

    public void Atualizar(Produto produto);
}
