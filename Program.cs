using Microsoft.EntityFrameworkCore;
// dotnet add package Microsoft.EntityFrameworkCore !!! встановлюємо пакети, інакше код не працюватиме, View > Terminal (або NuGet)
// dotnet add package Microsoft.EntityFrameworkCore.SqlServer !!!

namespace mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // дивимось модель та контекст бази даних в папці Models (спойлер: там нічого не змінилося))
            var builder = WebApplication.CreateBuilder(args);

            // отримуємо рядок підключення з конфігураційного файлу appsettings.json (ідемо туди і дивимося)
            // звісно, має бути піднятий SQL Server, перевірити дані для підключення можна в SQL Server Management Studio
            string? connection = builder.Configuration.GetConnectionString("DefaultConnection");

            // додаємо контекст бази даних (дивимось Student.cs та StudentContext.cs)
            builder.Services.AddDbContext<StudentContext>(options => options.UseSqlServer(connection));
            builder.Services.AddControllersWithViews();
            var app = builder.Build();
            app.UseStaticFiles();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}"); // тут Student - це назва саме контролера, а не моделі

            app.Run();
        }
    }
}