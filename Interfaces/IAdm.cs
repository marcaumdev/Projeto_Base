using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IAdm
{
    public void Inserir(Adm adm);

    public void Listar(Adm adm);

    public void Atualizar (Adm adm);

    public void Deletar (Adm adm);
 
}
