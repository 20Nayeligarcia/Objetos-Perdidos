using Microsoft.EntityFrameworkCore;
using ObjetosPerdidos.Models;
using ObjetosPerdidos.Hubs;

var builder = WebApplication.CreateBuilder(args);

//Notificacion 
builder.Services.AddSignalR();


// Conexión a DB
builder.Services.AddDbContext<ObjetosPerdidosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionObjetos")));

// Agregar soporte a sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.MapHub<NotificationHub>("/notificationHub");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
