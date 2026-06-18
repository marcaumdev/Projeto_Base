using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using estrutura_prova2_saep.Properties;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly EmpresaContext _context;

        public ProdutoRepository(EmpresaContext context)
        {
            _context = context;
        }
        public void Atualizar(Guid id, Produto produtoAtualizado)
        {
            Produto PAtualizado = _context.Produtos.Find(id.ToString())!;
            if (PAtualizado != null)
            {

                PAtualizado.Nome = produtoAtualizado.Nome;
                PAtualizado.MinimoEstoque = produtoAtualizado.MinimoEstoque;
                PAtualizado.MaximoEstoque = produtoAtualizado.MaximoEstoque;
                PAtualizado.QuantidadeEstoque = produtoAtualizado.QuantidadeEstoque;
                PAtualizado.DataCadastro = produtoAtualizado.DataCadastro;
                PAtualizado.ValorUnitario = produtoAtualizado.ValorUnitario;

            }

            _context.Produtos.Update(PAtualizado!);
            _context.SaveChanges();
        }

        public void Cadastrar(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }
        
        public void Deletar(Guid id)
        {
                Produto PDeletado = _context.Produtos.Find(id.ToString())!;
                if (PDeletado != null)
                {
                    _context.Produtos.Remove(PDeletado);
                }
                _context.SaveChanges();

        }

        public List<Produto> listarProdutos()
        {
            List<Produto> listaFilme = _context.Produtos.ToList();
            return listaFilme;
        }
    }
}
