using System.ComponentModel.DataAnnotations;

namespace ManyToMany.Model

{
    public class Course
    {
        public int Id { get; set; }

        public string CourseName { get; set; }

        public string CourseDuration { get; set; }
    }
}
