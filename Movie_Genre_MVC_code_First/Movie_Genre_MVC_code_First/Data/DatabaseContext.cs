using Microsoft.EntityFrameworkCore;
using Movie_Genre_MVC_code_First.Models;

using System.Data;

namespace Movie_Genre_MVC_code_First.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() { }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<Movie> Movies { get; set; }

        //configuration method
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        //       optionsBuilder.UseSqlServer("Server=localhost; Database = assignment2; Trusted_Connection= true; TrustServerCertificate=true;");
    }
}
