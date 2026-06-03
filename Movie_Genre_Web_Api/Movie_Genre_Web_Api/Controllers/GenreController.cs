using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Models;
using Movie_Genre_Web_Api.Repository;
using Movie_Genre_Web_Api.Services;

namespace Movie_Genre_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _service;
        private readonly ILogger<GenreController> _logger;
        public GenreController(IGenreService service, ILogger<GenreController> logger)
        {
            _service = service;
            _logger = logger;

        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> Get()
        {
            var genres = await _service.GetGenres();
            _logger.LogInformation("========= Genres fetched =========");
            return Ok(genres);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpPost]
        public async Task<ActionResult<Genre>> Post([FromBody] Genre genre)
        {
            if (ModelState.IsValid)
            {
                var newGenre = await _service.AddGenre(genre);
                _logger.LogInformation("======= Added a genre ======");
                return CreatedAtAction("GetById", new { id = newGenre.GenreId }, newGenre);
            }
            else
                return BadRequest(genre);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpGet("{id}")] //controller/<Stad Actions>/id?
        public async Task<ActionResult<Genre>> GetById([FromRoute] int id)
        {
            var genre = await _service.GetGenreById(id);
            if (genre != null)
                return Ok(genre);
            return NotFound();
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpPut("{id}")]
        public async Task<ActionResult<Genre>> PutGenre([FromRoute] int id, [FromBody] Genre genre)
        {
            if (ModelState.IsValid)
            {
                Genre? updGenre = await _service.UpdateGenre(id, genre);
                if (updGenre == null)
                {
                    return NotFound();
                }
                return Ok(genre); //Updation Successful
            }
            return BadRequest(genre);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGenre([FromRoute] int id)
        {
            bool result = await _service.DeleteGenre(id);
            if (result)
            {
                return NoContent(); // Deletion Successful
            }
            return NotFound(); //Not Found
        }
    }
}
