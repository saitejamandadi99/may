using Microsoft.EntityFrameworkCore;
using Contact_User_Web_Api.Model;
namespace Contact_User_Web_Api.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext()
        {
            
        }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }
        public virtual DbSet<User> Users { get; set; } 
        public virtual DbSet<Contact> Contacts{ get; set; } 
        public virtual DbSet<Contact_Details> Contact_Details { get; set; }
    }
}
