using Microsoft.AspNetCore.Components;
using TantaBlazorApp46.Models;
using TantaBlazorApp46.Services;

namespace TantaBlazorApp46.Pages.EmpPages
{
    public partial class AllEmpComponent
    {
        public List<Employee>  EmpList { get; set; }
        [Inject]//ask serviceprovide
        public IService<Employee> EmpService { get; set; }// = new EmployeeService();//DIP
        protected override void OnInitialized()
        {
            EmpList= EmpService.GetAll();
            base.OnInitialized();
        }
    }
}
