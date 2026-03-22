using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/**
 * @namespace ApiExamen
 * @brief     Contiene los objetos de respuesta y modelos para la lógica de negocio.
 */
namespace ApiExamen
{
    /**
     * @class   RespuestaSimple
     * @brief   Clase estándar para capturar el resultado de operaciones booleanas.
     * @details Utilizada para unificar el retorno de los Stored Procedures (vía ADO.NET) 
     * y las respuestas JSON provenientes del WebService REST.
     */
    public class RespuestaSimple
    {
        /// <summary>
        /// Indica si la acción (Agregar, Actualizar o Eliminar) se realizó correctamente.
        /// </summary>
        /// <value>True para éxito, False para errores de validación o excepciones.</value>
        public bool Exito { get; set; }

        /// <summary>
        /// Mensaje informativo devuelto por la base de datos o el servicio.
        /// </summary>
        /// <example>Error: El Id debe ser mayor a cero.</example>
        public string Descripcion { get; set; }
    }
}