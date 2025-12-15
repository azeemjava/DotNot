using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication5.Database;
using WebApplication6.Request;

[Route("api/[controller]")]
[ApiController]
public class GenerateRollId : ControllerBase
{
    private readonly NewDbContext _newDb;

    public GenerateRollId(NewDbContext newDb)
    {
        _newDb = newDb;
    }

    private async Task<string> GenerateRollId()  
    {
        string today = DateTime.UtcNow.ToString("dd-MM-yyyy");
        string prefix = today + "-";

        var lastRecord = await _newDb.Employee
            .Where(x => x.RollId.StartsWith(prefix))
            .OrderByDescending(x => x.RollId)
            .FirstOrDefaultAsync();

        int newNumber = 1;

        if (lastRecord != null)
        {
            string lastNumber = lastRecord.RollId.Split('-').Last();
            newNumber = int.Parse(lastNumber) + 1;
        }

        return prefix + newNumber.ToString("D5");
    }


    [HttpPost("AddEmployee")]
    public async Task<IActionResult> CreateStudent(EmployeeRequest req)
    {
        var rollId = await GenerateRollId();

        Employee data = new Employee
        {
            Name = req.Name,
            RollId = rollId,
            CreatedAtTime = DateTime.UtcNow,
            Status = req.Status
        };

        _newDb.Employee.Add(data);
        await _newDb.SaveChangesAsync();

        return Ok(data);
    }

}
