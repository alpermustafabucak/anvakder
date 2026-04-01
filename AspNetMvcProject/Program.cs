using Microsoft.EntityFrameworkCore;
using AspNetMvcProject.Data;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Dosya upload boyutu sınırlaması (5MB)
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 5 * 1024 * 1024; // 5MB
});

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBodySize = 5 * 1024 * 1024; // 5MB
});

// Entity Framework DbContext konfigürasyonu
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Statik dosyaları servis et
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// GUID tabanlı düzenleme route'u
app.MapControllerRoute(
    name: "editApplication",
    pattern: "Basvuru/Duzenle/{publicId:guid}",
    defaults: new { controller = "Basvuru", action = "Duzenle" });

// Dosya görüntüleme route'u
app.MapControllerRoute(
    name: "viewFile",
    pattern: "Basvuru/ViewFile/{publicId:guid}/{fileName}",
    defaults: new { controller = "Basvuru", action = "ViewFile" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
