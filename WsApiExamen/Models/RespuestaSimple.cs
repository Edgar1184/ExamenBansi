/**
 * @namespace WsApiExamen.Models
 * @brief     Contiene los objetos de transferencia de datos (DTO) y modelos de la API.
 */
namespace WsApiExamen.Models
{
    /**
     * @class   RespuestaSimple
     * @brief   Estructura genérica para respuestas de operaciones que no devuelven datos.
     * @details Se utiliza comúnmente para envolver los parámetros de salida (@CodigoRetorno y @DescRetorno)
     * de los procedimientos almacenados de inserción, actualización y borrado.
     */
    public class RespuestaSimple
    {
        /// <summary>
        /// Indica si la operación solicitada se completó con éxito.
        /// </summary>
        /// <value>True si fue exitosa; False en caso de error de validación o excepción.</value>
        public bool Exito { get; set; }

        /// <summary>
        /// Mensaje descriptivo sobre el resultado de la operación.
        /// </summary>
        /// <example>Registro insertado satisfactoriamente o Error: El ID ya existe.</example>
        public string Descripcion { get; set; }
    }
}