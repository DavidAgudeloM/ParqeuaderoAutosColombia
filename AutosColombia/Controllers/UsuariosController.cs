using Microsoft.AspNetCore.Mvc;

namespace AutosColombia.Controllers
{
    public class UsuariosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
