using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/{Controller}")]
[ApiController]

public class ProdutoController : ControllerBase
{
    private static List<Movimentacao> movimentacoes = new List<Movimentacao>();

    [HttpGet]

    public IActionResult Get()
    {
        return Ok(movimentacoes);
    }

    [HttpPost]

    public IActionResult Post(Movimentacao movimentacoes)
    {
        Movimentacao produto = new Movimentacao();

        return Ok(produto);
    }


    [HttpDelete]

    public IActionResult Delete(int id)
    {
        var movimentacao = movimentacoes.FirstOrDefault(p => p.id == id);

        if (movimentacao == null)
        {
            return NotFound();
        }
        else
        {
            movimentacoes.Remove(movimentacao);

            return NoContent();
        }
    }


}

