using Db_EF_CodeFirst.Data;
using Db_EF_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Db_EF_CodeFirst.Repository
{
    internal class MovieRepository: IMovieRepository
    {
        public MovieContext mv { get; set; }
        public MovieRepository()
        {
            mv = new MovieContext();
        }

        public void AddMovie()
        {
            Console.WriteLine("Enter the name of Movie");
            string name = Console.ReadLine();
            Console.WriteLine("Enter the Rating of the Movie");
            int.TryParse(Console.ReadLine(), out int rating);
            Console.WriteLine("Enter the Genre Id of the Movie");
            int.TryParse(Console.ReadLine(), out int genreId);

            var movie = new Movie { MovieName = name, MovieRating = rating, GenreId = genreId };
            mv.Movies.Add(movie);
            mv.SaveChanges();
        }

        public void ViewMovies()
        {
            var movies = mv.Movies.ToList();
            foreach(var movie in movies)
            {
                Console.WriteLine($"{movie.MovieId} -{movie.MovieName} -{movie.MovieRating}-{movie.GenreId}");
            }
            Console.WriteLine();
        }

        public Movie GetMovieById()
        {
            Console.WriteLine("Enter the Id to find record: ");
            int.TryParse(Console.ReadLine(), out int movieId);
            var movie = mv.Movies.Find(movieId);
            return movie;
        }

        public void UpdateMovie()
        {
            Console.WriteLine("\n--------Update Movie----------\n");
            var movie = GetMovieById();
            if(movie != null)
            {
                Console.WriteLine("Enter the name to update");
                string name = Console.ReadLine();
                Console.WriteLine("Enter the rating to update");
                int.TryParse(Console.ReadLine(), out int rating);
                Console.WriteLine("Enter the GenreId to update");
                int.TryParse(Console.ReadLine(), out int genreId);

                movie.MovieName = name;
                movie.MovieRating = rating;
                movie.GenreId = genreId;

                mv.Movies.Update(movie);
                mv.SaveChanges();
                return;
            }
            Console.WriteLine("Movie not found ");
        }

        public void DeleteMovie()
        {
            Console.WriteLine("\n--------Delete Movie-------\n");
            var movie = GetMovieById();
            if(movie != null)
            {
                mv.Movies.Remove(movie);
                mv.SaveChanges();
                return;
            }
            Console.WriteLine("Movie Not Found ");
        }
    }
}
