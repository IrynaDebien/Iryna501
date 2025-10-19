using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Iryna501.A4Controllers
{
    public class TimestampController : Controller  /*для работы с текущим временем в формате Unix Epoch*/
    {
        private readonly I4TimestampService _timestamp;

        public TimestampController(I4TimestampService timestamp)
        {
            _timestamp = timestamp;
        }

        public IActionResult Index()
        {
            ViewBag.Seconds = _timestamp.GetUnixSeconds();
            ViewBag.Milliseconds = _timestamp.GetUnixMilliseconds();
            ViewBag.EpochTime = _timestamp.GetEpochTime().ToString("yyyy-MM-dd HH:mm:ss");
            return View("/A3Views/Timestamp/Index.cshtml");
        }

        [HttpPost]
        public IActionResult Save()
        {
            _timestamp.SaveCurrentTimestamp();
            return RedirectToAction("Index");
        }
    }
}
