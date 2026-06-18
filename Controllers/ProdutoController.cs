using estrutura_prova2_saep.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers;

public class ProdutoController : ProdutoRepositoryI
{
    public IActionResult Index()
    {
        [HttpGet]
        public IActionResult Consultar()
        {

        }

        [HttpPost]
        public IActionResult Cadastrar()
        {

        }

        [HttpPut]
        public IActionResult Atualizar()
        {

        }

        [HttpDelete]
        public IActionResult Deletar()
        {

        }
    }
}
