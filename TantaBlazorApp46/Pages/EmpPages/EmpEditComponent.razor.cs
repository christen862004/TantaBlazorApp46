using Microsoft.AspNetCore.Components;
using TantaBlazorApp46.Models;
using TantaBlazorApp46.Services;

namespace TantaBlazorApp46.Pages.EmpPages
{
    public partial class EmpEditComponent
    {
        //id
        [Parameter]
        public int id { get; set; }
        //employee
        public Employee EmpObject { get; set; }
        public List<Department> DeptList { get; set; }
        //servicve
        [Inject]
        public IService<Employee> EmpService { get; set; }

        [Inject]
        public IService<Department> DeptService { get; set; }

        [Inject]
        public NavigationManager navManager { get; set; }
        protected override void OnInitialized()
        {
            EmpObject = EmpService.GetById(id);
            DeptList = DeptService.GetAll();
            base.OnInitialized();
        }
        public void Save()
        {
            Console.WriteLine("Data Save Success");
            navManager.NavigateTo("/emps");
        }
    }
}
