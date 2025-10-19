using System.Diagnostics;
using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A2Models;
using Microsoft.AspNetCore.Mvc;

namespace Iryna501.Controllers
{
    public class HomeController : Controller  /*обслуживает главную страницу, политику конфиденциальности и обработку ошибок*/
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            LogRequest("/Home/Index", 200);
            return View("/A3Views/Home/Index.cshtml");
        }

        public IActionResult Privacy()
        {
            LogRequest("/Home/Privacy", 200);
            return View("/A3Views/Log/Privacy.cshtml");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            LogRequest("/Home/Error", 500);
            return View("/A3Views/Shared/Error.cshtml", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }


        private void LogRequest(string url, int statusCode)
        {
            var log = new E5RequestLog
            {
                Timestamp = DateTime.UtcNow,
                Url = url,
                Username = User.Identity?.IsAuthenticated == true ? User.Identity.Name : null,
                StatusCode = statusCode
            };

            _context.RequestLogs.Add(log);
            _context.SaveChanges();
        }
    }
}
