namespace Labolatorium_ASP;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(o => o.Filters.Add<Labolatorium_ASP.Filters.GlobalExceptionFilter>());
        builder.Services.AddSingleton<Labolatorium_ASP.Middleware.RequestStats>();
        builder.Services.AddScoped<Labolatorium_ASP.Filters.LogActionFilter>();
        
        
        var app = builder.Build();
        app.UseMiddleware<Labolatorium_ASP.Middleware.RequestTimingMiddleware>();
        
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        
        app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
        
        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute("admin-area", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
        app.MapControllerRoute("books-by-year", "books/year/{year:int:min(1450)}",
            new { controller = "Book", action = "ByYear" });                    // ograniczenie int + min
        app.MapControllerRoute("books-by-isbn", "books/isbn/{isbn:regex(^\\d{{13}}$)}",
            new { controller = "Book", action = "ByIsbn" });                    // regex: dokładnie 13 cyfr
        app.MapControllerRoute("docs", "docs/{*path}",
            new { controller = "Home", action = "Docs" });                      // catch-all
        app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")   // segmenty opcjonalne
            .WithStaticAssets();
        
        app.Run();
    }
}