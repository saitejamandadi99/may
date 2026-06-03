using AutoMapper;
using Movie_Genre_Web_Api.DTO;
using Movie_Genre_Web_Api.Models;
namespace Movie_Genre_Web_Api.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Movie, MovieReadDTO>()
                .ForMember(dest => dest.GenreDesc, opt => opt.MapFrom(src => src.Genre.GenreDesc));
        }
    }
}
