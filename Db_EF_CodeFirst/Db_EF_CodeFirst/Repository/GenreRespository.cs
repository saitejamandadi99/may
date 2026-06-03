using Db_EF_CodeFirst.Data;
using Db_EF_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Db_EF_CodeFirst.Repository
{
    internal class GenreRespository : IGenreRepository
    {

        public MovieContext mv { get; set; }
        public GenreRespository()
        {
            mv = new MovieContext();
        }
        public void AddGenre()
        {
            Console.WriteLine("\n---Adding a new Entry-----\n");
            //using (MovieContext mv = new MovieContext())
            //{
                Console.WriteLine("Enter a new Genre code to add in the Database");
                string code = Console.ReadLine();
                Console.WriteLine("Enter a new Genre Desc to add in the Database");
                string desc = Console.ReadLine();

                var genre = new Genre { GenreCode = code, GenreDesc = desc };
                mv.Genres.Add(genre);
                mv.SaveChanges();
            //}
        }

        public void ViewGenre()
        {
            Console.WriteLine("\n---Viewing Entries-----\n");

            //using (MovieContext mv = new MovieContext())
            //{
                var genres = mv.Genres.ToList();
                foreach (var genre in genres)
                {
                    Console.WriteLine($"{genre.GenreId}-{genre.GenreCode}-{genre.GenreDesc}");
                }
                Console.WriteLine();
            //}
        }
        public Genre GetById()
        {
            //using (MovieContext mv = new MovieContext())
            //{
                Console.WriteLine("Enter The Id: ");
                int.TryParse(Console.ReadLine(), out int genreId);
                var genre = mv.Genres.Find(genreId);
                return genre;
            //}
        }

        public void UpdateGenre()
        {
            Console.WriteLine("\n---Updating a Entry-----\n");

            //using (MovieContext mv = new MovieContext())
            //{
                var genre = GetById();
                Console.WriteLine($"{genre.GenreId} - {genre.GenreCode}");
                if (genre != null)
                {
                    Console.WriteLine("Enter the updated Code: ");
                    genre.GenreCode = Console.ReadLine();
                    Console.WriteLine("Enter the updated Description: ");
                    genre.GenreDesc = Console.ReadLine();
                    mv.Genres.Update(genre);
                    mv.SaveChanges();
                    return;

                }
                Console.WriteLine("Did not found any genre with this id ");
            //}
        }

        public void DeleteGenre()
        {
            Console.WriteLine("\n---Deleting a  Entry-----\n");

            //using (MovieContext mv = new MovieContext())
            //{

                var genre = GetById();
                if (genre != null)
                {
                    mv.Genres.Remove(genre);
                    mv.SaveChanges();
                    return;
                }
                Console.WriteLine("Did not found any genre with this id ");

            //}
        }
    }
}
