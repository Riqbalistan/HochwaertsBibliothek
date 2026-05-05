using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Models;
using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<HochwaertsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HochwaertsDb")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<HochwaertsDbContext>();

// Services
builder.Services.AddScoped<VerleihService>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Identity Razor Pages aktivieren
app.MapRazorPages();

// MVC Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
