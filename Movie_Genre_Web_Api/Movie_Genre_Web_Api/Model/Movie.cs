using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Movie_Genre_Web_Api.Models
{
    public enum Status
    {
        Released,
        [Display(Name = "Not Released")]
        Not_Released
    }
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public Status Status { get; set; } //valued stored in int values

        public int Rating { get; set; }
        public DateTime ReleaseDate { get; set; }
        [ForeignKey("Genre")]
        public int GenreId { get; set; }

        public virtual Genre? Genre { get; set; }
    }
}
