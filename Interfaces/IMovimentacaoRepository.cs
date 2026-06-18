using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {
        public void BuscarMovimentacaoPorId(int id);

        public void InserirMovimentacao(Movimentacao movimentacao);

        public void AtualizarMovimentacao(int id, Movimentacao movimentacao);

        public void DeletarMovimentacao(int id);

        public List<Movimentacao> ListarMovimentacao();
    }
}
