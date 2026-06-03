using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Contact_Code_First.Models;
namespace User_Contact_Code_First.Data
{
    internal class UserContext : DbContext
    {
        public UserContext() { }

        public UserContext(DbContextOptions<UserContext> options) : base(options) { }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<Contact>Contacts { get; set; }

        public virtual DbSet<Contact_Details> Contact_Details { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => 
                    optionsBuilder.UseSqlServer("Server= localhost; Database= joins; Trusted_Connection= true; TrustServerCertificate= true");
    }
}
