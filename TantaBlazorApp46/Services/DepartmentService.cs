using TantaBlazorApp46.Models;

namespace TantaBlazorApp46.Services
{
    public class DepartmentService:IService<Department>
    {
        List<Department> departmentList;
        public DepartmentService()
        {
                departmentList = new List<Department>() { 
                    new Department(){Id=1,Name="sd1"},
                    new Department(){Id=2,Name="sd2"},
                    new Department(){Id=3,Name="sd3"}
                };
        }

        public List<Department> GetAll()
        {
            return departmentList;
        }

        public Department GetById(int id)
        {
            return departmentList.FirstOrDefault(d => d.Id == id);
        }
    }
}
