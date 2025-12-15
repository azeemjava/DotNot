using Microsoft.EntityFrameworkCore;
using WebApplication10.Model;

namespace WebApplication10.Database
{
    public class NewDbContext : DbContext
    {

        public NewDbContext(DbContextOptions<NewDbContext> options) : base(options) { }

        public DbSet<Student> Student { get; set; }

    }
}
