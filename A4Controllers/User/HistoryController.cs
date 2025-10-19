using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Iryna501.A4Controllers.User
{
    public class HistoryController : Controller /*просмотр истории входов текущего пользователя*/
    {
        private readonly I3UserAccessService _accessService;
        private readonly I4TimestampService _timestampService;

        public HistoryController(
            I3UserAccessService accessService,
            I4TimestampService timestampService)
        {
            _accessService = accessService;
            _timestampService = timestampService;
        }

        [HttpGet]
        public IActionResult LoginHistory(string ip, string agent, DateTime? date)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var access = _accessService.GetByLoginAsync(email).Result;
            var entries = _timestampService.GetByUser(access.UserId);

            if (!string.IsNullOrEmpty(ip))
                entries = entries.Where(e => e.IpAddress.Contains(ip)).ToList();

            if (!string.IsNullOrEmpty(agent))
                entries = entries.Where(e => e.UserAgent.Contains(agent)).ToList();

            if (date.HasValue)
                entries = entries.Where(e => e.EpochTime.Date == date.Value.Date).ToList();

            return View("/A3Views/User/LoginHistory.cshtml", entries);
        }
    }
}
