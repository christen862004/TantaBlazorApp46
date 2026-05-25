namespace TantaBlazorApp46.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
        public int DeptId { get; set; }

        public override string ToString()
        {
            return $"Id={Id}\t name={Name}\t salary={Salary}\t dept={DeptId}";
        }
    }
}
