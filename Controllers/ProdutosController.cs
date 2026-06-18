using estrutura_prova2_saep.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace estrutura_prova2_saep.Controllers
{
    [Route("/api/[Controller]")]
    public class ProdutosController : Controller
    {
        

        private readonly IProdutoRepository _produtoRepository;

        public ProdutosController(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        [HttpGet]

        IActionResult ListarProdutos()
        {
            try
            {
                return Ok(_produtoRepository.listarProdutos());
            }
            catch (Exception erro)
            {
                return BadRequest(erro);
            }
        }
    }
}
