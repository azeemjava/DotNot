using ManyToMany.Model;
using Microsoft.EntityFrameworkCore;

namespace ManyToMany.Database
{
    public class apiDbContext : DbContext
    {
        public apiDbContext(DbContextOptions<apiDbContext> options) : base (options)  { }

        public DbSet<Student> Student { get; set; }

        public DbSet<Course> Course { get; set; }

        public DbSet<StudentCourse> StudentCourse { get; set; }

    }
}
