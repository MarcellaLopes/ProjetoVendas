using ApVendas.Data;
using ApVendas.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Clientes.Any())
    {
        context.Clientes.AddRange(
            new Cliente { Nome = "Matheus Silva", Email = "matheus@gmail.com" },
            new Cliente { Nome = "Mariana Oliveira", Email = "mariana@gmail.com" },
            new Cliente { Nome = "Mayara Gonçalves", Email = "mayara@gmail.com" },
            new Cliente { Nome = "Gisele Lima", Email = "gisele@gmail.com" }
);

        context.SaveChanges();
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
