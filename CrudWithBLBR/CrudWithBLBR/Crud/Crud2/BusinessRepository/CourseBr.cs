using Crud2.BusinessRepository.IBusinessRepository;
using Crud2.Database;
using Crud2.Model;
using Crud2.Request;
using Microsoft.EntityFrameworkCore;

namespace Crud2.BusinessRepository
{
    public class CourseBr(NewDbContext db) : ICourseBr
    {
        public async Task<Course> AddCourse(CourseRequest request)
        {
            Course course = new()
            {
                CourseName = request.CourseName,
                Duration = request.Duration,
                Fees = request.Fees
            };

            db.Course.Add(course);
            await db.SaveChangesAsync();

            return course;
        }


        public async Task<List<Course>> GetAll()
        {
            return await db.Course.ToListAsync();
        }

        public async Task<Course> GetOne(int id)
        {
            return await db.Course.FirstOrDefaultAsync(x => x.Id == id);
        }
     
    }
}
