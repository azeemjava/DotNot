using Crud2.Model;
using Crud2.Request;

namespace Crud2.BusinessRepository.IBusinessRepository
{
    public interface ICourseBr
    {
        Task<Course> AddCourse(CourseRequest request);
        Task<List<Course>> GetAll();

    }
}
