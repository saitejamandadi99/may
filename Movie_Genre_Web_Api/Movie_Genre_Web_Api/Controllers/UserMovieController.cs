using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Services;

namespace Movie_Genre_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserMovieController : ControllerBase
    {
        private readonly IUserMovieService _service;
        public UserMovieController(IUserMovieService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            if (ModelState.IsValid)
            {
                var result = await _service.GetUsers();
                return Ok(result);
            }
            return BadRequest();
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] UserMovie user)
        {
            if (ModelState.IsValid)
            {
                var result = await _service.AddUser(user);
                return Ok(result);
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutUser(int id, UserMovie user)
        {
            if (ModelState.IsValid)
            {
                var result = await _service.UpdateUser(id, user);
                if(result == null)
                {
                    return NotFound("user not found");
                }
                return Ok(result); 
            }
            return BadRequest("cannot update user");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser([FromRoute] int id)
        {
            if (ModelState.IsValid)
            {
                var result = await _service.DeleteUser(id);
                if (result)
                {
                    return NoContent();
                }
                else
                {
                    return NotFound("did not found any user with id " + id);
                }
            }
            return BadRequest("cannot delete user");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetUserById([FromRoute] int id)
        {
            if (ModelState.IsValid)
            {
                var result = await _service.GetUserById(id);
                if(result == null)
                {
                    return NotFound("user not found with id " + id);
                }
                return Ok(result);
            }
            return BadRequest();
        }
    }
}
