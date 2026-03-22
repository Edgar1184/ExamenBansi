using Microsoft.EntityFrameworkCore;

/**
 * @namespace WsApiExamen.Models
 * @brief     Contiene las definiciones de modelos y el contexto de datos de la API.
 */
namespace WsApiExamen.Models
{
    /**
     * @class   ExamenContext
     * @extends DbContext
     * @brief   Contexto de base de datos de Entity Framework Core para la gestión de Exámenes.
     * @details Esta clase actúa como la unidad de trabajo (Unit of Work) encargada de 
     * comunicar las entidades de C# con las tablas físicas de SQL Server.
     */
    public class ExamenContext : DbContext
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ExamenContext"/>.
        /// </summary>
        /// <param name="options">Las opciones de configuración (Connection String, Proveedor de BD, etc.).</param>
        public ExamenContext(DbContextOptions<ExamenContext> options) : base(options) { }

        /// <summary>
        /// Conjunto de datos (Entity Set) que representa la tabla tblExamen.
        /// </summary>
        /// <value>Repositorio para realizar operaciones CRUD sobre Exámenes.</value>
        public DbSet<Examen> tblExamen { get; set; }

        /**
         * @brief   Configuración avanzada del modelo de datos mediante Fluent API.
         * @param   modelBuilder El constructor de modelos utilizado para mapear entidades.
         * @details Se utiliza para definir nombres de tablas, llaves primarias y relaciones
         * que no se pueden inferir mediante convenciones o Data Annotations.
         */
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeo explícito de la entidad Examen a la tabla física "tblExamen"
            modelBuilder.Entity<Examen>().ToTable("tblExamen");
        }
    }
}