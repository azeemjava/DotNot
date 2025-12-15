using Crud2.BusinessLogic.IBusinessLogic;
using Crud2.Request;
using Microsoft.AspNetCore.Mvc;

namespace Crud2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(ICourseBl courseBl) : ControllerBase
    {
        [HttpPost("AddCourse")]
        public async Task<IActionResult> AddCourse(CourseRequest request)
        {
            var result = await courseBl.AddCourse(request);
            return Ok(result);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await courseBl.GetAllCourses();
            return Ok(result);
        }

    }
}
