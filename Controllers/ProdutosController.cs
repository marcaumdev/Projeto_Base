
using estrutura_prova2_saep.models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;


namespace estrutura_prova2_saep.Controllers;


[Route("api/{controller}")]
[ApiController]
public class ProdutosController : Produto
{
    [HttpGet]
    public IActionResult Get(string id)
    {
        return (Produto)
    }

    [HttpPost]
    public IActionResult Post(string id)
    {

    }

}
