using ManyToMany.Enum;

namespace ManyToMany.Request
{
    public class StudentRequest
    {

    
             public int Id { get; set; }
            public string StudentName { get; set; }
            public int StudentAge { get; set; }
            public string StudentCity { get; set; }
            public List<string> Courses { get; set; }


    }
}
