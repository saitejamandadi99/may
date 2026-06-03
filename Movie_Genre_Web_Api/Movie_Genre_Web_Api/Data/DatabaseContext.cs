using Microsoft.EntityFrameworkCore;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Models;

using System.Data;

namespace Movie_Genre_Web_Api.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() { }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<Movie> Movies { get; set; }
        public virtual DbSet<UserMovie> UserMovie { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }


        //configuration method
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        //       optionsBuilder.UseSqlServer("Server=localhost; Database = assignment2; Trusted_Connection= true; TrustServerCertificate=true;");
    }
}
