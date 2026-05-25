using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TantaBlazorApp46.Models;
using TantaBlazorApp46.Services;

namespace TantaBlazorApp46
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");
            //Day2 Register service
            builder.Services.AddScoped<IService<Employee>, EmployeeService>();
            builder.Services.AddScoped<IService<Department>, DepartmentService>();
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
