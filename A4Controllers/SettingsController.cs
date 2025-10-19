using Microsoft.AspNetCore.Mvc;

namespace Iryna501.A4Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index() => View("/A3Views/Settings/Index.cshtml");
    }
}
