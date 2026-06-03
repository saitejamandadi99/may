using Db_EF_CodeFirst.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Db_EF_CodeFirst.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Db_EF_CodeFirst.Repository;
namespace Db_EF_CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //GenreRespository GenreRepo = new GenreRespository();
            //GenreRepo.ViewGenre();
            //GenreRepo.AddGenre();
            //GenreRepo.ViewGenre();
            //GenreRepo.UpdateGenre();
            //GenreRepo.ViewGenre();
            //GenreRepo.DeleteGenre();
            //GenreRepo.ViewGenre();

            MovieRepository movieRepo = new MovieRepository();
            movieRepo.ViewMovies();
            movieRepo.AddMovie();
            movieRepo.AddMovie(); movieRepo.AddMovie(); movieRepo.AddMovie(); movieRepo.AddMovie();
            movieRepo.ViewMovies();
            movieRepo.UpdateMovie();
            movieRepo.ViewMovies();
            movieRepo.DeleteMovie();
            movieRepo.ViewMovies();
        }

        
    }
}
