using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Db_EF_CodeFirst.Models
{
    internal class Movie
    {
        [Key] //primary key
        public int MovieId { get; set; }
        public string MovieName { get; set; }

        public int MovieRating { get; set; }

        [ForeignKey("Genre")]
        public int GenreId { get; set; }
        public virtual Genre? Genre { get; set; }
    }
}
