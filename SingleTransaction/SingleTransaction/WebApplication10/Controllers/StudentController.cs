using Microsoft.AspNetCore.Mvc;
using WebApplication10.Database;
using WebApplication10.Model;
using WebApplication10.Request;

namespace WebApplication10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly NewDbContext mNewDbContext;

        public StudentController(NewDbContext iNewDbContext)
        {
            mNewDbContext = iNewDbContext;
        }


//     Single Transaction Step 1

        [HttpPost("AddCourseWithTransaction")]
        public IActionResult AddCourseWithTransaction(StudentRequest request)
        {
            using var transaction = mNewDbContext.Database.BeginTransaction();

            try
            {
                // ❌ FAIL CONDITION: Mobile already exists → throw error
                var mobileExists = mNewDbContext.Student.Any(x => x.Mobile == request.Mobile);

                if (mobileExists)
                {
                    throw new Exception("Mobile number already exists!");
                }

                // ✅ SUCCESS CASE
                Student student = new Student()
                {
                    Name = request.Name,
                    Age = request.Age,
                    Mobile = request.Mobile,
                    Department = request.Department
                };

                mNewDbContext.Student.Add(student);
                mNewDbContext.SaveChanges();

                // Commit only if no error
                transaction.Commit();

                return Ok(student);
            }
            catch (Exception ex)
            {
                // Rollback transaction
                transaction.Rollback(); 
                return BadRequest("Transaction Failed **********************: " + ex.Message);
            }
        }
    }
}


//     Single Transaction Step 2


//[HttpPost("AddStudentAndCourse")]
//public IActionResult AddStudentAndCourse(StudentCourseRequest request)
//{
//    using var transaction = mNewDbContext.Database.BeginTransaction();
//    try
//    {
//        // 1) Insert Student
//        var student = new Student
//        {
//            Name = request.Name,
//            Age = request.Age,
//            Mobile = request.Mobile,
//            Department = request.Department
//        };
//        mNewDbContext.Student.Add(student);
//        mNewDbContext.SaveChanges();   // Commit 1 (inside transaction)

//        // 2) Insert Course
//        var course = new Course
//        {
//            CourseName = request.CourseName,
//            StudentId = student.Id     // FK
//        };

//        mNewDbContext.Course.Add(course);
//        mNewDbContext.SaveChanges();   // Commit 2 (inside transaction)

//        // SUCCESS → commit the whole transaction
//        transaction.Commit();

//        return Ok("Both Student & Course Saved");
//    }
//    catch (Exception ex)
//    {
//        // FAIL → rollback both
//        transaction.Rollback();
//        return BadRequest("Transaction Failed: " + ex.Message);
//    }
//}
