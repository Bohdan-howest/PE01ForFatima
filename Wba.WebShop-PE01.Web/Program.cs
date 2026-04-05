namespace Wba.WebShop_PE01.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "showCake",
                pattern: "{cakeId:int}",
                defaults: new { controller = "Cake", action = "ShowCake" });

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