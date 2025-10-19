using Microsoft.AspNetCore.Mvc;
using Iryna501.A5Services.Kdf;

namespace Iryna501.A4Controllers
{
    public class CryptoController : Controller    /*для генерации криптографических ключей и параметров доступа на основе пароля*/
    {
        private readonly IKdfService _kdf;

        public CryptoController(IKdfService kdf)
        {
            _kdf = kdf;
        }

        [HttpGet]
        public IActionResult GenerateKeys()
        {
            return View("/A3Views/Crypto/GenerateKeys.cshtml");
        }

        [HttpPost]
        public IActionResult GenerateKeys(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Введите пароль";
                return View("/A3Views/Crypto/GenerateKeys.cshtml");
            }

            var userId = Guid.NewGuid().ToString().ToUpper();
            var accessId = Guid.NewGuid().ToString().ToUpper();
            var salt = Guid.NewGuid().ToString().ToUpper();
            var dk = _kdf.Dk(password, salt);
            var timestamp = DateTime.UtcNow;

            ViewBag.Password = password;
            ViewBag.UserId = userId;
            ViewBag.AccessId = accessId;
            ViewBag.Salt = salt;
            ViewBag.Dk = dk;
            ViewBag.Timestamp = timestamp;

            return View("/A3Views/Crypto/GenerateKeys.cshtml");
        }
    }
}


