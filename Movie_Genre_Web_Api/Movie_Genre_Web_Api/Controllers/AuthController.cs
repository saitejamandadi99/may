using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie_Genre_Web_Api.DTO;
using Movie_Genre_Web_Api.Services;

namespace Movie_Genre_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthService service, ILogger<AuthController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("Login")]

        public async Task<ActionResult> Login(LoginRequestDTO login)
        {
            LoginResponseDTO response;
            if (ModelState.IsValid)
            {
                response = _service.Login(login);
                if(response.UserMovie != null)
                {
                    _logger.LogInformation("====== User Logged In ======");
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("===== Unauthorized User =======");
                    return Unauthorized();
                }
            }
            return BadRequest();
        }
    }
}
