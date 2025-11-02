
using Microsoft.AspNetCore.Mvc;

namespace m4RedesDeComputadores.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            // Obtém a lista de nomes de arquivos do diretório "wwwroot".
            var files = Directory.GetFiles("wwwroot").Select(Path.GetFileName);
            // Retorna a View correspondente (Index.cshtml), passando a lista de arquivos como modelo.
            return View(files);
        }
    }
}
