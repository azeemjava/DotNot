using OneToMany.Model;

namespace OneToMany.Response
{
    public class EmployeeResponse
    {

        public Employee employees { get; set;  }
        public List<ContactDetail> contactDetails { get; set; }




    }
}
