using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace estrutura_prova2_saep.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly EmpresaContext _empresaContext;
    public ProdutoRepository(EmpresaContext empresaContext)
    {
        empresaContext = _empresaContext!;
    }
    
    public void Atualizar(Produto produto)
    {
        try
        {
            var produtoAtualizado = _empresaContext.Produtos.Find(produto.IdProduto.ToString());
            if (produtoAtualizado != null)
            {
                produto.Nome = produtoAtualizado.Nome;
                produto.ValorUnitario = produtoAtualizado.ValorUnitario;
                produto.MinimoEstoque = produtoAtualizado.MinimoEstoque;
                produto.MaximoEstoque = produtoAtualizado.MaximoEstoque;
            }
            _empresaContext.Update(produto);
            _empresaContext.SaveChanges();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public Produto BuscarPorId(int id)
    {
        try
        {
            var produtoBuscado = _empresaContext.Produtos.Find(id);
            return produtoBuscado;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public void Cadastrar(Produto novoProduto)
    {
        try
        {
            Produto produto = new Produto();
            _empresaContext.Add(produto);
            _empresaContext.SaveChanges();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public void Deletar(Produto produto)
    {
        try
        {
            var produtoBuscado = _empresaContext.Produtos.Find(produto.IdProduto.ToString());
            if (produtoBuscado != null)
            {
                produtoBuscado = produto;
            }
            _empresaContext.Remove(produto);
            _empresaContext.SaveChanges();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public List<Produto> Listar(Produto listaProduto)
    {
        try
        {

        }
        catch (Exception)
        {

            throw;
        }
    }
}
