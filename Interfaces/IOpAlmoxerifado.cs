using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IOpAlmoxerifado
{
    public void Listar (OpAlmoxerifado opAlmoxerifado);

    public void Inserir(OpAlmoxerifado opAlmoxerifado);

    public void Atualizar(OpAlmoxerifado opAlmoxerifado);
}
