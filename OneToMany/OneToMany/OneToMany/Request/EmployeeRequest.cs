using OneToMany.Model;

namespace OneToMany.Request
{
    public class EmployeeRequest
    {

        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public string EmployeeCity { get; set; }

        public string EmployeeRole { get; set; }

        public List<ContactDetailRequest> contactDetailsRequest { get; set; }



    }
}
