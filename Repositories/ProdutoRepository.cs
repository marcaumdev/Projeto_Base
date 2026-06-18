using estrutura_prova2_saep.context;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using static System.Net.WebRequestMethods;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        private readonly EmpresaContext _context;
        public ProdutoRepository(EmpresaContext context)
        {
            _context = context;
        }


        public void Cadastrar(Nome NovoNome)
        {
            try
            {

                NovoNome.Nome = Guid.NewGuid().ToString();
                NovoNome.ValorUnitario = Guid.NewGuid().ToString();
                NovoNome.QuantidadeEstoque = Guid.NewGuid().ToString();
                NovoNome.MinimoEstoque = Guid.NewGuid();
                NovoNome.MaximoEstoque = Guid.NewGuid();

                _context.Nome.Add(NovoNome);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Movimentacao> Listar()
        {
            try
            {
                List<Movimentacao> listaMovimentacao = _context.Movimentacaos.ToList();

                return listaMovimentacao;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}

















