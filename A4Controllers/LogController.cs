using Iryna501.A1Data.B1Context;
using Microsoft.AspNetCore.Mvc;
using Iryna501.A1Data.B6DTOs;
using Microsoft.EntityFrameworkCore;

namespace Iryna501.A4Controllers
{
    public class LogController : Controller  /*для просмотра технических логов запросов*/
    {
        private readonly AppDbContext _context;

        public LogController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Logs()
        {
            var logs = await _context.RequestLogs
                .OrderByDescending(r => r.Timestamp)
                .Take(100)
                .Select(r => new T5LogDto
                {
                    Timestamp = r.Timestamp,
                    Url = r.Url ?? "—",
                    Username = r.Username ?? "—",
                    StatusCode = r.StatusCode,
                    Method = r.Method ?? "—",
                    IpAddress = r.IpAddress ?? "—",
                    DurationMs = r.DurationMs
                })
                .ToListAsync();

            return View("/A3Views/Log/Logs.cshtml", logs);

        }
    }
}
