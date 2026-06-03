using System.ComponentModel.DataAnnotations;
using Movie_Genre_MVC_code_First.Validations;

namespace Movie_Genre_MVC_code_First.Models
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Genre code is required")]

        [MaxLength(5,
        ErrorMessage = "Genre code should be 5 characters")]

        [GenreStart(
        ErrorMessage = "Genre code should start with G-")]
        public string GenreCode { get; set; }

        [Required(
        ErrorMessage = "Genre Description is required")]
        public string GenreDesc { get; set; }

        public virtual ICollection<Movie>? Movies { get; set; }
    }
}