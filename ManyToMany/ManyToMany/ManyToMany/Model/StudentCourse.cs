using System.ComponentModel.DataAnnotations;

namespace ManyToMany.Model
{
    public class StudentCourse
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }
    }
}
