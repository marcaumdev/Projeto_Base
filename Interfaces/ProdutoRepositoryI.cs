using estrutura_prova2_saep.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace estrutura_prova2_saep.Interfaces;

public interface IProdutoRepository
{
    public void Cadastrar(Produto produto);

    public void Listar();

    public Atualizar(Guid id);
}

