using Crud2.Model;
using Crud2.Request;

namespace Crud2.BusinessLogic.IBusinessLogic
{
    public interface ICourseBl
    {
        Task<Course> AddCourse(CourseRequest request);
        Task<List<Course>> GetAllCourses();
 
    }
}
