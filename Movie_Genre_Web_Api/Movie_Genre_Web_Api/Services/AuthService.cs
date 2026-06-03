using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Movie_Genre_Web_Api.DTO;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Repository;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;


namespace Movie_Genre_Web_Api.Services
{
    public class AuthService : IAuthService
    {

        private readonly IAuthRepository _repo;
        private readonly JWTSettings jwtsettings;
        public AuthService(IAuthRepository repo, IOptions<JWTSettings> options)
        {
            _repo = repo;
            jwtsettings = options.Value; //used to access the configured value in appsettings
        }
        LoginResponseDTO IAuthService.Login(LoginRequestDTO login)
        {
            var response = _repo.Login(login);
            if (response.IsSuccess)
            {
                response.Token = GenerateToken(response.UserMovie);
            }
            return response;
        }
        //method to generate the token that will be sent to the response. 
        string GenerateToken(UserMovie user)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsettings.SecretKey));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            //define a payload 
            var claims = new List<Claim>
            {
                new Claim("userId", user.UserId.ToString()),
                new Claim("name", user.UserName),
                new Claim("email", user.UserEmail),
                new Claim("role", user.UserRole.Role.ToString()),
                new Claim("myClaim", user.UserPhone),
            };

            var tokenoptions = new JwtSecurityToken(
                issuer: jwtsettings.Issuer, //take issuer from appsettings
                audience: jwtsettings.Audience, //take from the appsetting
                claims: claims,
                expires: DateTime.Now.AddMinutes(20),
                signingCredentials: signingCredentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenoptions);
            return tokenString;
        }
    }
}
