using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {

        private readonly IMovimentacaoRepository movimentacaoRepository;

        public void Cadastrar(Movimentacao movimentacao)
        {
            throw new NotImplementedException();
        }

        public void Listar()
        {
            
        }
    }
}
