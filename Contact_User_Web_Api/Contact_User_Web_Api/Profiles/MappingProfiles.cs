using AutoMapper;
using Contact_User_Web_Api.DTO;
using Contact_User_Web_Api.Model;

namespace Contact_User_Web_Api.Profiles
{
    public class MappingProfiles :Profile
    {
        public MappingProfiles()
        {
            CreateMap<User, UserRead>();
        }
    }
}
