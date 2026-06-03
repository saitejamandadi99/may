using Movie_Genre_MVC_code_First.Models;

namespace Movie_Genre_MVC_code_First.ViewModel
{
    public class ModelViewModel
    {
        public int MovieId { get; set; }
        public string Title { get; set; }

        public Status MovieStatus { get; set; }

        public int Rating { get; set; }

        public DateTime ReleaseDate { get; set; }
        public TimeSpan NoOfDays { get; set; }

        public string GenreCode { get; set; }

        public string GenreDesc { get; set; }
        public string Color { get; set; }
    }
}
