using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Movie_Genre_Web_Api.Model;

namespace Movie_Genre_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigValuesController : ControllerBase
    {
        private readonly AppSettings _settings;
        public ConfigValuesController(IOptions<AppSettings> settings)
        {
            _settings = settings.Value;
        }

        [HttpGet]
        public ActionResult TestValues()
        {
            return Ok(_settings);
        }
    }
}
