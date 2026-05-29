using KampusDuyuruSistemi.Application;
using Microsoft.AspNetCore.Mvc;

namespace KampusDuyuruSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var settings = ApplicationSettings.Instance;
            return Ok(new
            {
                appName    = settings.AppName,
                university = settings.University,
                version    = settings.Version,
                emailEnabled = settings.EmailEnabled,
                smsEnabled   = settings.SmsEnabled
            });
        }
    }
}