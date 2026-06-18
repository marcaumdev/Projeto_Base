using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces;

public interface IEmpresa
{
    public void Listar(EmpresaContext empresaContext);

    public void Inserir(EmpresaContext empresaContext);

    public void Atualizar(EmpresaContext empresaContext);
}
