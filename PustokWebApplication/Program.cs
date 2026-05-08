using Microsoft.EntityFrameworkCore;

namespace MVCTask__
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<DAL.AppDBContext>(options => {

                options.UseSqlServer("Server=PC_3_507_4\\SQLEXPRESS;Database=PustokBase;Trusted_Connection=true;Encrypt=false");
               });

            var app = builder.Build();
           
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.UseStaticFiles();

            app.Run();
        }
    }
}
