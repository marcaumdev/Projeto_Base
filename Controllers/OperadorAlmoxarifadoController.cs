using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperadorAlmoxarifadoController : ControllerBase
    {

        private readonly OperadorAlmoxarifado _operadorAlmoxarifado;

        public OperadorAlmoxarifadoController(OperadorAlmoxarifado operadorAlmoxarifado)
        {
            _operadorAlmoxarifado = operadorAlmoxarifado;
        }

        [HttpPost]
        public IActionResult Inserir(OperadorAlmoxarifado operadorAlmoxarifado) {
            var novoOperador = new OperadorAlmoxarifado();

        }

        [HttpGet]
        public IActionResult Consultar()
        {
            return Ok(operadorAlmoxarifado);
        }



    }
}
