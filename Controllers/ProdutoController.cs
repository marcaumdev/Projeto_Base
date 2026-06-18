using Microsoft.AspNetCore.Mvc;

namespace estrutura_prova2_saep.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
