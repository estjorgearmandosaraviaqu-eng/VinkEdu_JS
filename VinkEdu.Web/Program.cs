
using Microsoft.EntityFrameworkCore;
using VinkEdu.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar Razor Pages
builder.Services.AddRazorPages();

// Configurar conexión con SQL Server
builder.Services.AddDbContext<VinkEduDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("VinkEduConnection")
    )
);

var app = builder.Build();

// Configurar el funcionamiento de la aplicación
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

app.Run();
