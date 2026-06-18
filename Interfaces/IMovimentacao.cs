using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IMovimentacao
{
    public void Listar(Movimentacao movimentacao);

    public void Inserir(Movimentacao movimentacao);

    public void Atualizar(Movimentacao movimentacao);
}
