using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    public class ProdutoController : Controller
    {
        ProdutoController(ProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }
            
    }
}
