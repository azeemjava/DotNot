using Crud2.Database;
using Crud2.Model;
using Crud2.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {

        private readonly NewDbContext mNewDbContext;
        public CourseController(NewDbContext iNewDbContext)
        {
            mNewDbContext = iNewDbContext;
        }

        [HttpPost("AddCourse")]
        public IActionResult create(CourseRequest courseRequest)
        {
            Course course = new Course()
            {
                CourseName = courseRequest.CourseName,
                Duration = courseRequest.Fees,
                Fees = courseRequest.Fees
            };

            mNewDbContext.Course.Add(course);
            mNewDbContext.SaveChanges();

            return Ok(course);

        }

        [HttpPut("updateCourse{id}")]
        public IActionResult update(int id, CourseRequest courseRequest)
        {

            var courseFind = mNewDbContext.Course.FirstOrDefault(e => e.Id == id);

            if (courseFind != null)
            {

                courseFind.CourseName = courseRequest.CourseName;
                courseFind.Duration = courseRequest.Duration;
                courseFind.Fees = courseRequest.Fees;

                mNewDbContext.Course.Update(courseFind);
                mNewDbContext.SaveChanges();

                return Ok(courseFind);

            }
            else
            {
                return NotFound("Not Found " + id);
            }

        }

        [HttpGet("GetAll")]
        public IActionResult getAll()
        {
            var courseAll = mNewDbContext.Course.ToList();
            if (courseAll.Count > 0)
            {
                return Ok(courseAll);
            }
            else
            {
                return NotFound("No Data");
            }
        }


        [HttpGet("GetOne{id}")]
        public IActionResult getOne(int id)
        {
            var getOne = (from ob in mNewDbContext.Course
                          where ob.Id == id
                          select ob)
                          .FirstOrDefault();

            if (getOne != null)
            {
                return Ok(getOne);

            }
            else
            {
                return NotFound("no found this " + id);
            }
        }

        [HttpDelete("DeleteAll")]
        public IActionResult deleteAll()
        {
            var course = mNewDbContext.Course.ToList();

            if (course.Count > 0) {

                mNewDbContext.Course.RemoveRange(course);
                mNewDbContext.SaveChanges();

                return Ok("Deleted All");
            }
            else
            {
                return NotFound("no datas ");

            }
        }

        [HttpDelete("delete{id}")]
        public  IActionResult deleteOne(int id)
        {
            var deleteCourseOne = mNewDbContext.Course.FirstOrDefault( e => e.Id == id);

            if (deleteCourseOne != null) {

                mNewDbContext.Course.Remove(deleteCourseOne);
                mNewDbContext.SaveChanges();

                return Ok("deleted "+ id);
            }
            else
            {

                return NotFound(" no data " + id); 
                
            }
        }


    }
}