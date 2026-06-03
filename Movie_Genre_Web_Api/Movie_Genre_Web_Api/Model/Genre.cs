using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Movie_Genre_Web_Api.Models
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }

        public string GenreCode { get; set; }
        public string GenreDesc { get; set; }
        [JsonIgnore]
        public virtual ICollection<Movie>? Movies { get; set; }
    }
}