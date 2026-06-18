using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoRepository _produtoRepository;
    public ProdutoController(IProdutoRepository produtoRepository)
	{
		_produtoRepository = produtoRepository; 
	}
	[HttpPost]
	public IActionResult Cadastrar(Produto produto)
	{

	}
}
