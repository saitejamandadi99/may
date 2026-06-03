using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Db_EF_CodeFirst.Models;
namespace Db_EF_CodeFirst.Data
{
    internal class MovieContext : DbContext
    {
        public MovieContext() { } //default constructor

        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {

        }

        public virtual DbSet<Genre> Genres { get; set; }

        public virtual DbSet<Movie> Movies { get; set; }

        //On configuration method to override and specify the connection string 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer("Server= localhost; Database = joins; Trusted_Connection = true;TrustServerCertificate= true;");

    }
}
