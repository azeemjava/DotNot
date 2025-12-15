using Crud2.BusinessLogic.IBusinessLogic;
using Crud2.BusinessRepository.IBusinessRepository;
using Crud2.Model;
using Crud2.Request;

namespace Crud2.BusinessLogic
{
    public class CourseBl(ICourseBr courseBr) : ICourseBl
    {
        public async Task<Course> AddCourse(CourseRequest request)
        {
            return await courseBr.AddCourse(request);
        }

     
        public async Task<List<Course>> GetAllCourses()
        {
            return await courseBr.GetAll();
        }

    }
}
