using Microsoft.EntityFrameworkCore;
using OneToOne.Model;

namespace OneToOne.Databse
{
    public class apiDbContext : DbContext
    {

        public apiDbContext(DbContextOptions<apiDbContext> options )  : base (options) {}

        public DbSet<User> User { get; set; }
        public DbSet<Adhar> Adhar { get; set; }



    }
}
