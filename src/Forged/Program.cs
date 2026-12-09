using Forged.Components;
using Forged.Data;
using Forged.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=forged.db"));

var app = builder.Build();

//// Skapa databas och seed demo-användare
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    db.Database.EnsureCreated();
//    if (!db.Users.Any())
//    {
//        db.Users.Add(new User
//        {
//            Name = "Demo User",
//            Email = "demo@forged.app",
//            PasswordHash = "demo"
//        });
//        db.SaveChanges();
//    }
//}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();