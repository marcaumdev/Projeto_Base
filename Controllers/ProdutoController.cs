using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
namespace estrutura_prova2_saep.Controllers;

    [Route("api/{controller}")]
    [ApiController]
    public class ProdutoController 
    {

    private static List<Produto> produtos = new List<Produto>();

    [HttpGet]
        public IActionResult Get ()
        {
            return Ok (produtos);
        }

    [HttpPost]
    public IActionResult Post ()
    {
         produtos.Add (new Produto)
         {
             
         }
    }
 
    [HttpDelete]
    public IActionResult Delete (int id)
    {
        var produto = produtos.FirstOrDefault(p => p.Id == id);
        if (produto == null)
        {
            return NotFound;
        } else
        {
            produtos.Remove(produto);

            return NoContent;
        }
    }

}
