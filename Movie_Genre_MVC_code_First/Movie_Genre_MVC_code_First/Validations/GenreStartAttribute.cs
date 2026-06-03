using System.ComponentModel.DataAnnotations;

namespace Movie_Genre_MVC_code_First.Validations
{
    public class GenreStartAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false;
            }

            string genreCode = value.ToString();
            return genreCode.StartsWith("G-");
        }
    }
}