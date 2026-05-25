using Microsoft.AspNetCore.Components;
using TantaBlazorApp46.Models;
using TantaBlazorApp46.Services;

namespace TantaBlazorApp46.Pages.EmpPages
{
    public  partial class EmpDetailComponent
    {
        //id
        [Parameter]
        public int id { get; set; }
        //employee
        public Employee EmpObject { get; set; }
        //servicve
        [Inject]
        public IService<Employee>   EmpService { get; set; }
        protected override void OnInitialized()
        {
            EmpObject= EmpService.GetById(id);
            base.OnInitialized();
        }
    }
}
