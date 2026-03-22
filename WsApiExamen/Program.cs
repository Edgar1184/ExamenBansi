using Microsoft.EntityFrameworkCore;
using WsApiExamen.Models;

/**
 * @namespace WsApiExamen
 * @brief     Namespace raíz del proyecto Web API Examen.
 */
namespace WsApiExamen
{
    /**
     * @class   Program
     * @brief   Clase de inicio (Entry Point) de la aplicación.
     * @details Configura el host de la web, registra los servicios en el contenedor 
     * de dependencias (DI) y define el pipeline de ejecución de HTTP (Middleware).
     */
    public class Program
    {
        /**
         * @brief   Punto de entrada principal del ejecutable.
         * @param   args Argumentos de línea de comandos pasados al iniciar la app.
         */
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ============================================================
            // CONFIGURACIÓN DE SERVICIOS (Dependency Injection)
            // ============================================================

            /// <summary>
            /// Registro de Entity Framework Core con SQL Server.
            /// Se obtiene la cadena de conexión desde appsettings.json.
            /// </summary>
            builder.Services.AddDbContext<ExamenContext>(options =>
                options.UseSqlServer(builder.Configuration
                    .GetConnectionString("BdiExamenConnection")));

            /// <summary>
            /// Agrega soporte para controladores de API con atributos.
            /// </summary>
            builder.Services.AddControllers();

            /// <summary>
            /// Configuración de Swagger/OpenAPI para la documentación automática.
            /// </summary>
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ============================================================
            // CONFIGURACIÓN DEL PIPELINE HTTP (Middleware)
            // ============================================================

            /**
             * @note Habilitar Swagger siempre en desarrollo para pruebas.
             * Para producción, se recomienda restringir el acceso a la UI.
             */
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                // Middleware para producción si es necesario
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            /// <summary>
            /// Mapeo de rutas de los controladores registrados.
            /// </summary>
            app.MapControllers();

            /// <summary>
            /// Inicia la escucha de peticiones HTTP.
            /// </summary>
            app.Run();
        }
    }
}