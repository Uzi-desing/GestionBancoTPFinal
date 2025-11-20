using Microsoft.AspNetCore.Mvc;

namespace GestionBancoTPFinal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
