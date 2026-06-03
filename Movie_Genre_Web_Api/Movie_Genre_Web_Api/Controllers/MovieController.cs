using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie_Genre_Web_Api.DTO;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Models;
using Movie_Genre_Web_Api.Repository;
using Movie_Genre_Web_Api.Services;
using System.Runtime.CompilerServices;
namespace Movie_Genre_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _service;
        private readonly IMapper _mapper;
        public MovieController(IMovieService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpGet]
        //public async Task<ActionResult<IEnumerable<Movie>>> Get()
        //{
        //    return Ok(await _service.GetMovies());
        //}

        public async Task<ActionResult<IEnumerable<Movie>>> Get()
        {
            var movies = await _service.GetMovies();
            var result = _mapper.Map<IEnumerable<MovieReadDTO>>(movies);
            return Ok(result);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpPost]
        public async Task<ActionResult> Post([FromBody]Movie movie)
        {
            if (ModelState.IsValid)
            {
                var newMovie = await _service.AddMovie(movie);
                return CreatedAtAction("GetById", new { id = newMovie.MovieId }, newMovie);
            }
            return BadRequest(movie);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetById([FromRoute] int id)
        {
            var movie = await _service.GetMovieById(id);
            if (movie != null)
                return Ok(movie);
            else
                return NotFound();
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpPut("{id}")]
        public async Task<ActionResult<Movie>> PutMovie([FromRoute] int id, [FromBody] Movie movie)
        {
            if (ModelState.IsValid)
            {
                var updateMovie = await _service.UpdateMovie(id, movie);
                if(updateMovie == null)
                {
                    return NotFound();
                }
                return Ok(movie);
            }
            return BadRequest(movie);
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpDelete("{id}")]
        public async Task<ActionResult<Movie>> DeleteMovie([FromRoute] int id)
        {
            var result = await _service.DeleteMovie(id);
            if (result)
                return NoContent();
            else
                return NotFound();
        }
        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]


        [HttpGet("ByGenreId/{genreid}")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetByGenreId([FromRoute] int genreid)
        {
            var movies = await _service.GetByGenreId(genreid);
            return Ok(movies);
        }

        [Authorize(Roles = nameof(Role.ADMIN) + "," + nameof(Role.MEMBER))]

        [HttpGet("ByGenreCode/{genrecode}")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetByGenreCode([FromRoute] string genrecode)
        {
            var movies = await _service.GetByGenreCode(genrecode);
            return Ok(movies);
        }
    }

}