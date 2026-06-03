using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Movie_Genre_MVC_code_First.Models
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
        [Required(ErrorMessage ="Movie Title is Required")]
        [MinLength(3, ErrorMessage ="Length should be minimum 3 characters")]
        public string MovieTitle { get; set; }
        [Required(ErrorMessage ="Status is Required")]
        public Status Status { get; set; } //valued stored in int values

        [Range(1,5)]
        public int Rating { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString ="{0:yyyy-MM-dd}")]
        public DateTime ReleaseDate { get; set; }
        [ForeignKey("Genre")]
        public int GenreId { get; set; }

        public virtual Genre? Genre { get; set; }
    }
}
