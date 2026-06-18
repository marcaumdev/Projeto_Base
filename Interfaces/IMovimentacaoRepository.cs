using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {
        public void Cadastrar(Movimentacao movimentacao);

        public void Listar();

        public void Atualizar(Guid id);
    }
}
