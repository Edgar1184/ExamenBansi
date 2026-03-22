using System.ComponentModel.DataAnnotations;

/**
 * @namespace WsApiExamen.Models
 * @brief     Espacio de nombres destinado a los modelos de datos de la API.
 */
namespace WsApiExamen.Models
{
    /**
     * @class   Examen
     * @brief   Representa la entidad de negocio Examen para el mapeo de base de datos.
     * @details Esta clase se utiliza para la transferencia de datos (DTO) y 
     * la persistencia en la tabla tblExamen mediante Entity Framework.
     */
    public class Examen
    {
        /// <summary>
        /// Identificador único del examen (Primary Key).
        /// </summary>
        /// <value>Obtiene o establece el valor de idExamen.</value>
        [Key]
        public int idExamen { get; set; }

        /// <summary>
        /// Nombre descriptivo o título del examen.
        /// </summary>
        /// <example>Examen BANSI, Evaluación Técnica C#</example>
        public string Nombre { get; set; }

        /// <summary>
        /// Información detallada o descripción del propósito del examen.
        /// </summary>
        public string Descripcion { get; set; }
    }
}
