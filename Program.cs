using Microsoft.EntityFrameworkCore;
using WeddingP.Data;

var builder = WebApplication.CreateBuilder(args);

if (app.Environment.IsDevelopment())
{
    using var scope =
        app.Services.CreateScope();
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    // Primijeni sve migracije
    await context.Database.MigrateAsync();

    // Dodaj fake podatke
    await DataSeeder.SeedAsync(context);
}

builder.Logging.AddConsole()
  .SetMinimumLevel(
    LogLevel.Information);


builder.Services.AddDbContext
  <AppDbContext>(options =>
    options.UseNpgsql(
      builder.Configuration
        .GetConnectionString(
          "DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var app = builder.Build();

// Automatski seed pri pokretanju
if (app.Environment.IsDevelopment())
{
    using var scope =
        app.Services.CreateScope();
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    // Primijeni sve migracije
    await context.Database.MigrateAsync();

    // Dodaj fake podatke


    app.UseHttpsRedirection();

    app.UseRouting();

    app.UseAuthorization();

    app.MapStaticAssets();
    app.MapRazorPages()
   .WithStaticAssets();


    app.Run();
}

public partial class Program { }