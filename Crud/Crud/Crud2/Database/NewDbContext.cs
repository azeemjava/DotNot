using Crud2.Model;
using Microsoft.EntityFrameworkCore;

namespace Crud2.Database
{
    public class NewDbContext : DbContext
    {

        public NewDbContext(DbContextOptions<NewDbContext> options) : base(options) { }


        public DbSet<Course> Course { get; set; }


    }
}
