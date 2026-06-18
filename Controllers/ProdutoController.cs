using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
   
        [Route("api/{Controller}")]
        [ApiController]

    public class ProdutoController : ControllerBase
    {
            private static  List<Produto> produtos = new List<Produto>();

            [HttpGet]

            public IActionResult Get()
            { 
                return Ok (produtos);
            }

        [HttpPost]

        public IActionResult Post(Produto produtos)
        {
            Produto produto = new Produto();

            return Ok(produto);
        }

        [HttpDelete]

        public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.id == id);

            if (produto == null)
            {
                return NotFound();
            }
            else
            {
                produtos.Remove(produto);

                return NoContent();
            }
        }

        
    }
}
