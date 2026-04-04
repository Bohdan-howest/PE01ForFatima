namespace Wba.WebShop_PE01.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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

            app.MapControllerRoute(
                name: "showCake",
                pattern: "/{cakeId:int}",
                defaults: new { controller = "Cakes", Action = "ShowCake" }
                );

            app.MapControllerRoute(
            name: "cakesSearch",
            pattern: "Search/Cakes/{flavor}/{maxPrice}",
            defaults: new { controller = "Search", action = "CakesByFlavorAndPrice" });

            app.MapControllerRoute(
                name: "iceCreamSearch",
                pattern: "Search/IceCream/{available}/{maxPrice}",
                defaults: new { controller = "Search", action = "AvailableIceCreamsByPrice" });

            app.MapControllerRoute(
                name: "sweetSearch",
                pattern: "Search/Sweets/{manufacturer}/{available}",
                defaults: new { controller = "Search", action = "SweetsByManufacturerAndAvailability" });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
