using Microsoft.EntityFrameworkCore;
using CarpoolingSystemPhase3.Models;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<CarpoolingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarpoolingDB")));

// MVC (Q1)
builder.Services.AddControllersWithViews();

// API controllers (Q2a)
builder.Services.AddControllers();

// CORS (Q2b Remote Client)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowRemoteClient", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowRemoteClient");   // must be BEFORE MapControllers
app.UseAuthorization();

// Enable API attribute routing: /api/PassengerApi/...
app.MapControllers();

// MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
