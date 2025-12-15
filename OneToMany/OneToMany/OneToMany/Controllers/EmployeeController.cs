using Microsoft.AspNetCore.Mvc;
using OneToMany.Database;
using OneToMany.Model;
using OneToMany.Request;
using OneToMany.Response;

namespace OneToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly apiDbContext mapiDbContext;

        public EmployeeController(apiDbContext iapiDbContext)
        {
            mapiDbContext = iapiDbContext;
        }

        [HttpPost("AddEmployee")]
        public IActionResult Create(EmployeeRequest employeeRequest)
        {
            if (employeeRequest == null || employeeRequest.contactDetailsRequest == null || !employeeRequest.contactDetailsRequest.Any())
            {
                return BadRequest("Invalid Payload");
            }

            var employee = new Employee
            {

                EmployeeName = employeeRequest.EmployeeName,
                EmployeeCity = employeeRequest.EmployeeCity,
                EmployeeRole = employeeRequest.EmployeeRole,
                CreatedAtTime =  DateTime.UtcNow

            };

            mapiDbContext.Employee.Add(employee);
            mapiDbContext.SaveChanges();

            foreach (var item in employeeRequest.contactDetailsRequest)
            {
                var contactDetail = new ContactDetail
                {
                    MobileNumber = item.MobileNumber,
                    SimCompany = item.SimCompany,
                    EmployeeId = employee.EmployeeId 
                };

                mapiDbContext.ContactDetail.Add(contactDetail);
            }

            mapiDbContext.SaveChanges();

            return Ok(new
            {
                Message = "Created Successfully",
            });
        }



        [HttpPut("updateEmployee")]
        public IActionResult UpdateEmployee(EmployeeRequest employeeRequest)
        {
            var findEmployee = mapiDbContext.Employee.FirstOrDefault(x => x.EmployeeId == employeeRequest.EmployeeId);

            if (findEmployee == null)
            {
                return NotFound("Employee not found");
            }

            findEmployee.EmployeeName = employeeRequest.EmployeeName;
            findEmployee.EmployeeCity = employeeRequest.EmployeeCity;
            findEmployee.EmployeeRole = employeeRequest.EmployeeRole;
            findEmployee.CreatedAtTime = DateTime.UtcNow;

            mapiDbContext.Employee.Update(findEmployee);
            mapiDbContext.SaveChanges();


        //    List<ContactDetail> contactDetail = new();
            if (employeeRequest.contactDetailsRequest != null && employeeRequest.contactDetailsRequest.Any())
            {
                foreach (var item in employeeRequest.contactDetailsRequest)
                {
                    var findContact = mapiDbContext.ContactDetail.FirstOrDefault(c => c.ContactId == item.ContactId && c.EmployeeId == findEmployee.EmployeeId);

                    if (findContact != null)
                    {
                        findContact.MobileNumber = item.MobileNumber;
                        findContact.SimCompany = item.SimCompany;

                      //  contactDetail.Add(findContact);

                       mapiDbContext.ContactDetail.Update(findContact);
                    }
                   
                }

                mapiDbContext.SaveChanges();
            }

            var updatedContacts = mapiDbContext.ContactDetail .Where(c => c.EmployeeId == findEmployee.EmployeeId).ToList();

            return Ok(updatedContacts);
        }


        [HttpDelete("deleteOne{id}")]
            public IActionResult deleteOne(int id)
        {

            var getEmployee = (from employees in mapiDbContext.Employee
                               where employees.EmployeeId == id
                               select employees).FirstOrDefault();

            if(getEmployee == null)
            {
                return NotFound("not");
            }
            else
            {

                var getContactDetailList = (from contactDetails in mapiDbContext.ContactDetail
                                            where contactDetails.EmployeeId == id
                                            select contactDetails).ToList();

                mapiDbContext.ContactDetail.RemoveRange(getContactDetailList);
                mapiDbContext.Employee.Remove(getEmployee);

                mapiDbContext.SaveChanges();

                return Ok($"Deleted This {id}");

            }

        }



        [HttpDelete("deleteAll")]
        public IActionResult deleteAll()
        {
            var getAllEmployee = (from employee in mapiDbContext.Employee
                                  select employee).ToList();

            var getAllContactdetails = (from contactDetail in mapiDbContext.ContactDetail
                                        select contactDetail).ToList();


            if (getAllContactdetails.Count == 0)
            {
                return NotFound("NOT");
            }
         
                mapiDbContext.ContactDetail.RemoveRange(getAllContactdetails);


            if (getAllEmployee.Count == 0)
            {
                return NotFound("NOT");
            }
            else
            {

                mapiDbContext.Employee.RemoveRange(getAllEmployee);
                mapiDbContext.SaveChanges();
                return Ok("Deleted All");

            }
        }

        [HttpGet("getAll{id}")]
        public IActionResult getOneEmplopyee(int id)
        {
            var getOneEmployees = mapiDbContext.Employee.FirstOrDefault(x => x.EmployeeId == id);

            if(getOneEmployees == null)
            {
                return NotFound("not found");
            }
            else
            {
                var getone = (from employeeses in mapiDbContext.Employee
                              join contactDetails in mapiDbContext.ContactDetail
                              on employeeses.EmployeeId equals contactDetails.EmployeeId into groups
                              where employeeses.EmployeeId == id
                              select new EmployeeResponse
                              {
                                  employees = employeeses,
                                  contactDetails = groups.ToList()
                              }).FirstOrDefault();

                return Ok(getone);
                     
            }
        }



        [HttpGet("getAll")]
        public IActionResult getEmplopyeeAll()
        {

            var getAll = (from employeeses in mapiDbContext.Employee
                          join contactDetails in mapiDbContext.ContactDetail
                          on employeeses.EmployeeId equals contactDetails.EmployeeId into groups
               
                          select new EmployeeResponse
                          {
                              employees = employeeses,
                              contactDetails = groups.ToList()

                          }).ToList();

            if (getAll == null)
            {
                return NotFound("not found");
            }
            else
            {
                

                return Ok(getAll);

            }
        }

    }
}
