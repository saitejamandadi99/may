using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Movie_Genre_Web_Api.DTO
{
        //view model 
    public class MovieReadDTO
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public int Rating { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string GenreDesc { get; set; } //belongs to genre 


    }
}
