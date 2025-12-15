using Microsoft.EntityFrameworkCore;
using OneToMany.Model;

namespace OneToMany.Database
{
    public class apiDbContext : DbContext
    {

        public apiDbContext(DbContextOptions<apiDbContext> options) : base(options){ }


        public DbSet<Employee> Employee { get; set; }
        public DbSet<ContactDetail> ContactDetail { get; set; }

    }
}
