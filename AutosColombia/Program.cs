using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".AutosColombia.Session";
    options.Cookie.HttpOnly = true;
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseStaticFiles();
app.UseSession();

app.Use(async (context, next) =>
{
    var path = (context.Request.Path.Value ?? "").ToLowerInvariant();

    var requiereLogin =
        path.StartsWith("/vehiculos") ||
        path.StartsWith("/celdas") ||
        path.StartsWith("/parqueo") ||
        path.StartsWith("/usuarios") ||
        path.StartsWith("/accesos");

    if (requiereLogin)
    {
        var usuario = context.Session.GetString("usuario");
        if (string.IsNullOrWhiteSpace(usuario))
        {
            context.Response.Redirect("/Login/Index");
            return;
        }
    }

    if (path.StartsWith("/accesos"))
    {
        var rol = context.Session.GetString("rol") ?? "";
        if (!string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.Redirect("/Parqueo/Index");
            return;
        }
    }

    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
