using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacaoController : ControllerBase
    {
        private readonly Movimentacao _movimentacao;

        public MovimentacaoController(Movimentacao movimentacao)
        {
            _movimentacao = movimentacao;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok("Lista de Movimentação");
        }
    }
}
