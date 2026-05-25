using TantaBlazorApp46.Models;

namespace TantaBlazorApp46.Services
{
    public class EmployeeService : IService<Employee>
    {
        List<Employee> employees;
        public EmployeeService()
        {
            employees = new List<Employee>() { 
                new Employee(){ Id=1,Name="ahmed",Salary=10000,DeptId=1},
                new Employee(){ Id=2,Name="sara",Salary=20000,DeptId=2},
                new Employee(){ Id=3,Name="mohamed",Salary=30000,DeptId=3},
            };
        }
        public List<Employee> GetAll()
        {
            return employees;
        }

        public Employee GetById(int id)
        {
            return employees.FirstOrDefault(e => e.Id == id);
        }
    }
}
