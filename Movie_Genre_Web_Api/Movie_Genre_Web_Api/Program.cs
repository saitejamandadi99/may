
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Profiles;
using Movie_Genre_Web_Api.Repository;
using Movie_Genre_Web_Api.Services;
using System.Text;
using System.Text.Json.Serialization;
using Serilog;
using Movie_Genre_Web_Api.Custom;
namespace Movie_Genre_Web_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day).CreateLogger(); //rollinginterval is used for creating the new logs files based on data time year or minute etc. 
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //adding logging 
            builder.Logging.AddConsole();
            builder.Host.UseSerilog();


            //services and repos dependency injection 
            builder.Services.AddScoped<IGenreRepository, GenreRepository>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IUserMovieRepository, UserMovieRepository>();
            builder.Services.AddScoped<IUserMovieService, UserMovieService>();
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();

            //after configurinng app settings sections in appsetting.json we can access it in any code - page
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails(); //for standarized error
            

            builder.Services.AddControllers().AddJsonOptions(options => { options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; });



            builder.Services.AddAutoMapper(opt => opt.AddProfile(typeof(MappingProfiles)));


            builder.Services.AddDbContext<DatabaseContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseConnection"));
            });

            builder.Services.AddScoped<IAuthService, AuthService>();


            //Get the value of Secret key from appsettings.json
            var mysecretkey = builder.Configuration["JWT:SecretKey"] ?? throw new InvalidOperationException("JWT Secret key is missing");

            //add the Authentication Service
            builder.Services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            })
            .AddJwtBearer(options =>
            {
                //Create Token validation Parameters - and check those when token is sent by user in request
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(mysecretkey))
                };
            });

            //Configure the Service for JWT params to be available from appsettings.json anywhere\
            builder.Services.Configure<JWTSettings>(builder.Configuration.GetSection("JWT"));

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Movie Rental Issue"
                });

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter JWT token like: Bearer {your token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = "Bearer",
                        Type = ReferenceType.SecurityScheme
                    }
                };

                options.AddSecurityDefinition(
                    "Bearer",
                    securityScheme);

                options.AddSecurityRequirement(new OpenApiSecurityRequirement{
                {
                    securityScheme,Array.Empty<string>()
                }
                });
            });




            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseExceptionHandler(); 
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie rental App");
                options.EnablePersistAuthorization();
            });

            app.MapControllers();

            app.Run();
        }
    }
}
