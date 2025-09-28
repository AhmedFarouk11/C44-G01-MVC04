using Ikea.Bll.Services;
using Ikea.Dal.Contexts;
using Ikea.Dal.Reposatories.DepartmentRepo;
using Microsoft.EntityFrameworkCore;

namespace Ikea.Pl
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDepartmentReposatory, DepartmentRepostory>();
            builder.Services.AddScoped<IdepartmentServices, DepartmentServices>();
            var app = builder.Build();

        


            app.UseRouting();

 

            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
