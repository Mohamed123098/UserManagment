using Microsoft.EntityFrameworkCore;
using UserManagment.Models;

namespace UserManagment
{
    public class UserContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;database=UserManagament;trusted_connection=true;trustservercertificate=true");
        }

    }
}
