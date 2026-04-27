using Microsoft.EntityFrameworkCore;
using TrailA.Models;
using TrailA.Repo.Implmintaion;
using TrailA.Repo.INterfac;
using TrailA.VM;

namespace TrailA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(s => s.UseSqlServer(builder.Configuration.GetConnectionString("Def")));
            builder.Services.AddScoped<IUserr, UserRepo>();
            builder.Services.AddScoped<IDriver, DriverRepo>();
            builder.Services.AddScoped<IVehicleType, VehicleTypeRepo>();
            builder.Services.AddScoped<IRide, RidRepo>();
           
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
