using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IAdmSistemaRepository
    {
        public void Inserir(AdmSistema admSistema);

        public void Consultar();

        public void ConsultarUsuario(Guid id);

        public void Atualizar(Guid id, AdmSistema admSistema);

        public void Deletar(Guid id);


    }
}
