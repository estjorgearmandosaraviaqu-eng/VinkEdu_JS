
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VinkEdu.Desktop.Forms;
using VinkEdu.Infrastructure.Data;
using VinkEdu_JS;

namespace VinkEdu_JS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Crear el contenedor de servicios
            var servicios = new ServiceCollection();

            // Configurar la conexión con SQL Server
            servicios.AddDbContext<VinkEduDbContext>(options =>
                options.UseSqlServer(
                    "Server=localhost;Database=VinkEduDB;Integrated Security=True;TrustServerCertificate=True;"
                )
            );

            // Registrar los formularios
            servicios.AddTransient<VinkEdu.Desktop.Forms.LoginForm>();
            servicios.AddTransient<LoginForm>();

            // Construir el proveedor de servicios
            using (var proveedor = servicios.BuildServiceProvider())
            {
                // Crear un ámbito para administrar la conexión
                using (var ambito = proveedor.CreateScope())
                {
                    var serviciosAmbito = ambito.ServiceProvider;

                    // Abrir primero el login
                    var login = serviciosAmbito.GetRequiredService<VinkEdu.Desktop.Forms.LoginForm>();

                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        // Si el acceso es correcto, abrir el dashboard
                        var dashboard = serviciosAmbito.GetRequiredService<LoginForm>();

                        Application.Run(dashboard);
                    }
                }
            }
        }
    }
}

