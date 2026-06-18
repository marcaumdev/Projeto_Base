using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using estrutura_prova2_saep.Properties;

namespace estrutura_prova2_saep.Repositories;

public class ProdutoRepository : IProdutoRepository

{
    private readonly EmpresaContext _empresaContext;

    public ProdutoRepository(EmpresaContext empresaContext)
    {
        _empresaContext = empresaContext;
    }

    public void Atualizar(Produto produto)
    {
        Produto produtoAtializado = _empresaContext.Produtos.Find(ToString);
        if (produtoAtializado != null)
        {
            produtoAtializado.Nome = produto.Nome;
            produtoAtializado.MinimoEstoque = produto.MinimoEstoque;
            produtoAtializado.MaximoEstoque = produto.MaximoEstoque;
            produtoAtializado.QuantidadeEstoque = produto.QuantidadeEstoque;
            produtoAtializado.DataCadastro = produto.DataCadastro;
            produtoAtializado.ValorUnitario = produto.ValorUnitario;



        }
    }

    public void Cadastrar(Produto produto)
    {
        _empresaContext.Produtos.Add(produto); 
        _empresaContext.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        Produto PDeletar = _empresaContext.Produtos.Find();
        if (PDeletar != null)
        {
            _empresaContext.Produtos.Remove(PDeletar);
        }
        _empresaContext.SaveChanges();
    }

    public void Listar(Guid id, Produto produtoAtualizado)
    {
        throw new NotImplementedException();
    }

    public List<Produto> ListarProduto()
    {
        throw new NotImplementedException();
    }
}
