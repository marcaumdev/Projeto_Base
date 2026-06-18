using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IOperadorAlmoxarifadoRepository
    {
        public void Inserir(OperadorAlmoxarifado operadorAlmoxarifado);

        public void Consultar(OperadorAlmoxarifado operadorAlmoxarifado);

        public void ConsultarUsuario(Guid id);

        public void Atualizar(Guid id, OperadorAlmoxarifado operadorAlmoxarifado);
    }
}
