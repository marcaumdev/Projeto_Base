using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using estrutura_prova2_saep.Properties;

namespace estrutura_prova2_saep.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {

        private readonly EmpresaContext _context;

        public MovimentacaoRepository(EmpresaContext context)
        {
            _context = context;
        }

        public void Cadastrar(Movimentacao movimentacao)
        {
            throw new NotImplementedException();
        }
    }
}
