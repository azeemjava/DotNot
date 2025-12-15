using ManyToMany.Database;
using ManyToMany.Model;
using ManyToMany.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly apiDbContext mapiDbContext;
        public StudentController(apiDbContext iapiDbContext) {         
                    mapiDbContext = iapiDbContext;
             }


        [HttpPost("create")]
        public IActionResult Create(StudentRequest request)
        {
            var student = new Student
            {
                StudentName = request.StudentName,
                StudentAge = request.StudentAge,
                StudentCity = request.StudentCity
            };

            mapiDbContext.Student.Add(student);
            mapiDbContext.SaveChanges();

            foreach (var courseEnum in request.Courses)
            {
                var course = mapiDbContext.Course.FirstOrDefault(c => c.CourseName == courseEnum.ToString());

                if (course != null)
                {

                    StudentCourse studentCourse = new StudentCourse
                    {
                        StudentId = student.Id,
                        CourseId = course.Id
                    };


                    mapiDbContext.StudentCourse.Add(studentCourse);
                }

            }
            mapiDbContext.SaveChanges();

            return Ok("Created Successfully");
        }


 [HttpGet("getAll")]
public IActionResult GetAll()
{
    var data = (from s in mapiDbContext.Student
                select new
                {
                    s.Id,
                    s.StudentName,
                    s.StudentAge,
                    s.StudentCity,  Courses = (from sc in mapiDbContext.StudentCourse
                                   join c in mapiDbContext.Course
                                   on sc.CourseId equals c.Id
                                   where sc.StudentId == s.Id
                                   select new 
                                   {
                                   c.Id,
                                   c.CourseName,
                                   c.CourseDuration
                                   }).ToList()
                }).ToList();

            if(data.Count > 0)            {
                return Ok(data);

            }
            else
            {
                return NotFound("Null Data");
            }
        }




    }
}
