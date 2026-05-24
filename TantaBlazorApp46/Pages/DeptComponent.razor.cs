using TantaBlazorApp46.Models;

namespace TantaBlazorApp46.Pages
{
    public partial class DeptComponent
    {
        public int SelectedDeptID { get; set; } = 2;
        public List<Department> DeptList { get; set; }
        public Department DepartmentObj { get; set; }
        public DeptComponent()
        {
            DeptList = new List<Department>() {
            new Department() { Id=1,Name="SD1"},
            new Department() { Id=2,Name="SD2"},
            new Department() { Id=3,Name="SD3"},
            new Department() { Id=4,Name="SD4"},
            new Department() { Id=5,Name="SD5"},
        };
           // DepartmentObj=new Department() { Id=1,Name="SD"};
        }
        public void LoadDept()
        {
            //dom reach html element read value 
            DepartmentObj = DeptList.FirstOrDefault(d => d.Id == SelectedDeptID);
        }
    }
}
