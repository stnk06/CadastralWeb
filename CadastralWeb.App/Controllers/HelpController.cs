using Microsoft.AspNetCore.Mvc;

namespace CadastralWeb.App.Controllers
{
    public class HelpController : Controller
    {
        // GET: Help
        public IActionResult Index()
        {
            return View();
        }
    }
}