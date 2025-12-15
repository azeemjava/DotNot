using System.ComponentModel.DataAnnotations;

namespace OneToMany.Model
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string EmployeeCity { get; set; }

        public string EmployeeRole { get; set; }

        public DateTime CreatedAtTime { get; set; }


    }
}
