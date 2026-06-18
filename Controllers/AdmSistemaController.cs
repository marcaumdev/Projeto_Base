using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdmSistemaController : ControllerBase
    {
        [HttpPost]



        [HttpGet]
        public IActionResult Consultar() {
            return Ok("Lista de Adms do Sistema");
        }

    }
}
