using Db_EF_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Db_EF_CodeFirst.Repository
{
    internal interface IGenreRepository
    {
        void AddGenre();
        void UpdateGenre();
        void ViewGenre();
        void DeleteGenre();

        Genre GetById();
    }
}
