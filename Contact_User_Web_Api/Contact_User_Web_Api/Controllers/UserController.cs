using Contact_User_Web_Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Services;
using AutoMapper;
using Contact_User_Web_Api.DTO;
namespace Contact_User_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<User>>> Get()
        //{
        //    var users = await _userService.GetUsers();
        //    return Ok(users);
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserRead>>> Get()
        {
            var users = await _userService.GetUsers();
            var result = _mapper.Map<IEnumerable<UserRead>>(users);
            return Ok(result);
        } 

        [HttpPost]

        public async Task<ActionResult<User>> Post([FromBody]User user)
        {
            if (ModelState.IsValid)
            {
                var newUser = await _userService.AddUser(user);
                return CreatedAtAction("GetById", new { id = newUser.UserId }, newUser);
            }
            else
                return BadRequest(user);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult> GetById([FromRoute] int id)
        {
            var user = await _userService.GetById(id);
            if(user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<User>> PutUser([FromRoute] int id, [FromBody] User user)
        {
            if (ModelState.IsValid)
            {
                var genre = await _userService.UpdateUser(id, user);
                if(genre == null)
                {
                    return NotFound();
                }
                return Ok(genre);
            }
            return BadRequest(user);
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> DeleteUser([FromRoute] int id)
        {
            bool user = await _userService.DeleteUser(id);
            if(user)
            {
                return NoContent();
            }
            return NotFound();

        }
    }
}
