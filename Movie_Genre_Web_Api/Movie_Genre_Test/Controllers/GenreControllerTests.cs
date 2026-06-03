using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Movie_Genre_Web_Api.Controllers;
using Movie_Genre_Web_Api.Services;
using Movie_Genre_Web_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie_Genre_Web_Api.Models;



namespace Movie_Genre_Test.Controllers
{
    public class GenreControllerTests
    {
        private readonly Mock<IGenreService> _mockService;
        private readonly Mock<ILogger<GenreController>> _mockLogger;
        private readonly GenreController _controller;
        private List<Genre> genres;

        public GenreControllerTests()
        {
            //arrange
            _mockLogger = new Mock<ILogger<GenreController>>();
            _mockService = new Mock<IGenreService>();


            //pass the mock objects in the controller of the controller
            _controller = new GenreController(_mockService.Object, _mockLogger.Object);
            genres = new List<Genre>
            {
                new Genre{GenreId = 1, GenreDesc="Action"},
                new Genre{GenreId = 2, GenreDesc="Comedy"}
            };

            _mockService.Setup(s => s.GetGenres()).ReturnsAsync(genres);



        }

        [Fact]

        public async Task Get_Genres_Returns_OkGenres()
        {
            //act
            var result = await _controller.Get();

            //assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task Get_ActionExecute_Returns_NoOfGenres()
        {
            var result = await _controller.Get();

            //assert 
            var okresult = Assert.IsType<OkObjectResult>(result.Result);

            var genres = Assert.IsAssignableFrom<IEnumerable<Genre>>(okresult.Value);
            Assert.Equal(2, genres.Count());
        }

        [Fact]

        public async Task Post_Genre_Returns_Genre()
        {

            //arrange
            var newGenre = new Genre
            {
                GenreId = 3,
                GenreCode = "HOR",
                GenreDesc = "Horror"
            };

            _mockService.Setup(s => s.AddGenre(newGenre)).ReturnsAsync(newGenre);

            //act

            var result = await _controller.Post(newGenre);

            //assert

            var postResult = Assert.IsType<CreatedAtActionResult>(result.Result);

        }


        //checking the returned object
        [Fact]
        public async Task Test_post_returned_CreatedGenreObject()
        {
            var newGenre = new Genre
            {
                GenreId = 3,
                GenreCode = "HOR",
                GenreDesc = "Horror"
            };

            _mockService.Setup(s => s.AddGenre(newGenre)).ReturnsAsync(newGenre);

            //act

            var result =await _controller.Post(newGenre);

            //assert

            var postResult = Assert.IsType<CreatedAtActionResult>(result.Result);

            var genre = Assert.IsAssignableFrom<Genre>(postResult.Value); //checks if the postresult value is genre type 

            Assert.Equal("Horror", genre.GenreDesc);
            Assert.Equal(3, genre.GenreId);

        }
    }
}
