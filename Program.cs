using Microsoft.EntityFrameworkCore;
using WEB_DO_THE_THAO.Models;

namespace cua_hang_the_thao
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddSession();//admin

            builder.Services.AddControllersWithViews();

            // Cấu hình DbContext
            builder.Services.AddDbContext<Cua_hang_the_thao_tungtitContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 👉 Cấu hình session
            builder.Services.AddDistributedMemoryCache(); // Cache để session hoạt động
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Timeout sau 30p
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Middleware
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage(); // Hiện lỗi chi tiết khi dev
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession(); // Middleware xử lý session

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Admins}/{action=Dashboard}/{id?}");
            app.Run();


        }
    }
}
