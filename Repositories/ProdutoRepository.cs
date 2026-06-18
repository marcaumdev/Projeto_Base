using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly EmpresaContext _context;

        public ProdutoRepository(EmpresaContext context)
        {
            _context = context;
        }



        public void AtualizarProduto(int id, Produto produto)
        {
            if(_context.Produtos.Find(id) != null)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
            }
        }

        public void buscarIdproduto(int id)
        {
            try
            {
                _context.Produtos.Find(id);
            }
            catch
            {
                throw;
            }
            
        }

        public void DeletarProduto(int id)
        {
            try
            {
                if (_context.Produtos.Find(id) != null)
                {
                    _context.Produtos.Remove(_context.Produtos.Find(id)!);
                    _context.SaveChanges();
                }
            }
            catch
            {
                throw;
            }
            
        }

        public void InserirProduto(Produto produto)
        {
            try
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
            }
            catch
            {

                throw;
            }
        }

        public List<Produto> listarProdutos()
        {
           return _context.Produtos.OrderBy(p => p.Nome).OrderBy(p => p.DataCadastro).ToList();
        }
    }
}
