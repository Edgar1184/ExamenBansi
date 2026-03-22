using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/**
 * @namespace ApiExamen
 * @brief     Contiene las definiciones de modelos para el consumo de servicios y base de datos.
 */
namespace ApiExamen
{
    /**
     * @class   ExamenModel
     * @brief   Modelo de datos para la entidad Examen en la capa de lógica/cliente.
     * @details Esta clase es un espejo de la estructura en la base de datos (tblExamen) 
     * y permite la serialización/deserialización JSON para la comunicación con el WebService.
     */
    public class ExamenModel
    {
        /// <summary>
        /// Identificador único del examen. 
        /// Corresponde a la llave primaria en SQL Server.
        /// </summary>
        /// <value>Valor entero del ID.</value>
        public int idExamen { get; set; }

        /// <summary>
        /// Nombre o título asignado al examen.
        /// </summary>
        /// <example>Examen de Programación III</example>
        public string Nombre { get; set; }

        /// <summary>
        /// Descripción detallada de los temas o requisitos del examen.
        /// </summary>
        public string Descripcion { get; set; }
    }
}