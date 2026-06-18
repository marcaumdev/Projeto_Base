using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        EmpresaContext _context;

        MovimentacaoRepository(EmpresaContext context)
        {
            _context = context;
        }



        public void AtualizarMovimentacao(int id, Movimentacao movimentacao)
        {
            if (_context.Movimentacaos.Find(id) != null)
            {
                _context.Movimentacaos.Find(id);


                _context.Movimentacaos.Update(movimentacao);
                _context.SaveChanges();
            }
        }

        public void BuscarMovimentacaoPorId(int id)
        {
            try
            {
                _context.Movimentacaos.Find(id);
            }
            catch
            {
                throw;
            }

        }

        public void DeletarMovimentacao(int id)
        {
            try
            {
                if (_context.Produtos.Find(id) != null)
                {
                    _context.Movimentacaos.Remove(_context.Movimentacaos.Find(id)!);
                    _context.SaveChanges();
                }
            }
            catch
            {
                throw;
            }

        }

        public void InserirMovimentacao(Movimentacao movimentacao)
        {
            try
            {
                _context.Movimentacaos.Add(movimentacao);
                _context.SaveChanges();
            }
            catch
            {

                throw;
            }
        }

        public List<Movimentacao> ListarMovimentacao()
        {
            return _context.Movimentacaos.OrderBy(p => p.Tipo).OrderBy(p => p.DatetimeMovimentacao).ToList();
        }
    }
}
