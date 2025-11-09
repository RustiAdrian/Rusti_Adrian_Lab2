using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rusti_Adrian_Lab2.Data;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<Rusti_Adrian_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Rusti_Adrian_Lab2Context") ?? throw new InvalidOperationException("Connection string 'Rusti_Adrian_Lab2Context' not found.")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", () => Results.Redirect("/Books"));

app.Run();