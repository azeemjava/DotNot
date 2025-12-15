using Crud2.Database;
using Crud2.Model;
using Crud2.Service.IService;
using CrudWithDapperQuery.SQLQuery.Course;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Crud2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController (ISqlService msqlService): ControllerBase
    {
   
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetCoursesAsync()
        {
            List<Course> courses = new List<Course>();

            using (NpgsqlConnection npgsqlConnection = msqlService.GetNpgsqlConnection())
            {
                await npgsqlConnection.OpenAsync();

                var userResponses = await npgsqlConnection.QueryAsync<Course>(UserResource.GetCourse);
                courses = userResponses.ToList();

                await npgsqlConnection.CloseAsync();
            }

            return Ok(courses);
        }
    }

}