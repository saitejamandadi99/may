using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Db_EF_CodeFirst.Models;

namespace Db_EF_CodeFirst.Repository
{
    internal interface IMovieRepository
    {
        void AddMovie();
        void ViewMovies();
        void UpdateMovie();
        void DeleteMovie();
        Movie GetMovieById();
    }
}
