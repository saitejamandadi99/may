
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Db_EF_CodeFirst.Models
{
    internal class Genre
    {
        [Key]
        public int GenreId { get; set; }
        public string GenreCode { get; set; }

        public string GenreDesc { get; set; }

        public virtual ICollection<Movie>? Movies { get; set; } //nullable  

    }
}
