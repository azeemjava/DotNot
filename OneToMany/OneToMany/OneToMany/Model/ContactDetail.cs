using System.ComponentModel.DataAnnotations;

namespace OneToMany.Model
{
    public class ContactDetail
    {

        [Key]
        public int ContactId { get; set; }

        public string MobileNumber { get; set; }

        public string SimCompany { get; set; }

        public int EmployeeId { get; set; }


    }
}
