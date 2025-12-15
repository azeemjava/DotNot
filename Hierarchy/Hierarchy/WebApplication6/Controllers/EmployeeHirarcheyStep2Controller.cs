using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication5.Database;
using WebApplication6.Model;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeHirarcheyStep2Controller : ControllerBase
    {
        private readonly NewDbContext _newDb;
        public EmployeeHirarcheyStep2Controller(NewDbContext newDb)
        {
            _newDb = newDb;
        }


        [HttpGet("GetHierarchyWithCEO/{id}")]
        public IActionResult GetHierarchyWithCEO(int id)
        {
            var employees = _newDb.Company
                                  .OrderBy(x => x.HierarchyOrder)
                                  .ToList();

            var dict = employees.ToDictionary(x => x.Id, x => new
            {
                x.Id,
                x.Name,
                x.PhNumber,
                x.Email,
                x.Role,
                x.HierarchyIndex,
                x.CreatedDateTime,
                Under = new List<object>()
            });

            // Build tree
            foreach (var emp in dict.Values)
            {
                if (emp.HierarchyIndex != 0 && dict.ContainsKey(emp.HierarchyIndex))
                {
                    dict[emp.HierarchyIndex].Under.Add(emp);
                }
            }

            if (!dict.ContainsKey(id))
                return NotFound("Employee not found");

            // Include CEO node itself
            var result = dict[id];

            return Ok(result);
        }



    }
}
