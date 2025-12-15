using Microsoft.EntityFrameworkCore;
using WebApplication6.Model;

namespace WebApplication5.Database
{
    public class NewDbContext : DbContext
    {
        public NewDbContext (DbContextOptions<NewDbContext> options) : base(options) { }

       public  DbSet<Employee> Employee { get; set; }

        public DbSet<Company> Company { get; set; }

    }
}
