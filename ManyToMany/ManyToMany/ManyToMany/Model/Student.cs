using System.ComponentModel.DataAnnotations;

namespace ManyToMany.Model
{
    public class Student
    {
       
        public int Id { get; set; }

        public string StudentName { get; set; }

        public int StudentAge { get; set; }

        public string StudentCity { get; set; }

    }
}
